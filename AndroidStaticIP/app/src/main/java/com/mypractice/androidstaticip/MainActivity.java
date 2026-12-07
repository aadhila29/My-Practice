package com.mypractice.androidstaticip;

import android.app.Activity;
import android.content.ActivityNotFoundException;
import android.content.ClipData;
import android.content.ClipboardManager;
import android.content.Intent;
import android.os.Bundle;
import android.provider.Settings;
import android.graphics.Color;
import android.graphics.Typeface;
import android.text.InputType;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.ScrollView;
import android.widget.TextView;
import android.widget.Toast;

public final class MainActivity extends Activity {
    private final int ink = Color.rgb(24, 34, 48);
    private final int muted = Color.rgb(83, 100, 118);
    private EditText addressInput;
    private EditText maskInput;
    private EditText gatewayInput;
    private EditText dns1Input;
    private EditText dns2Input;
    private TextView resultText;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        ScrollView scrollView = new ScrollView(this);
        scrollView.setFillViewport(true);
        LinearLayout page = new LinearLayout(this);
        page.setOrientation(LinearLayout.VERTICAL);
        page.setPadding(dp(24), dp(28), dp(24), dp(28));
        page.setBackgroundColor(Color.rgb(243, 246, 250));
        scrollView.addView(page);

        TextView title = text("Wi-Fi IP Helper", 26, true);
        page.addView(title);
        TextView intro = text(
                "Prepare manual IPv4 settings for a Wi-Fi network on this Android phone.",
                15, false);
        intro.setTextColor(muted);
        addSpace(page, intro, 16);

        addressInput = field(page, "IP address", "Example: 192.168.1.25");
        maskInput = field(page, "Subnet mask or prefix length", "Example: 255.255.255.0 or 24");
        gatewayInput = field(page, "Gateway", "Example: 192.168.1.1");
        dns1Input = field(page, "Preferred DNS", "Example: 1.1.1.1");
        dns2Input = field(page, "Alternate DNS (optional)", "Example: 8.8.8.8");

        Button checkButton = button("Validate and show settings");
        page.addView(checkButton, buttonLayout());
        checkButton.setOnClickListener(view -> validateAndShow());

        resultText = text("Your settings will appear here after validation.", 15, false);
        resultText.setTextColor(muted);
        addSpace(page, resultText, 14);

        Button copyButton = button("Copy settings");
        page.addView(copyButton, buttonLayout());
        copyButton.setOnClickListener(view -> copySettings());

        Button wifiButton = button("Open Android Wi-Fi settings");
        page.addView(wifiButton, buttonLayout());
        wifiButton.setOnClickListener(view -> openWifiSettings());

        TextView note = text(
                "Android does not let a regular app change protected Wi-Fi settings directly. " +
                "After opening Wi-Fi settings, edit the connected network, open Advanced options, " +
                "change IP settings to Static, and enter the values shown above. " +
                "Use values supplied by your router or network administrator. This applies to Wi-Fi, not mobile data.",
                14, false);
        note.setTextColor(muted);
        addSpace(page, note, 18);

        setContentView(scrollView);
    }

    private EditText field(LinearLayout parent, String label, String hint) {
        TextView labelView = text(label, 14, true);
        addSpace(parent, labelView, 4);

        EditText input = new EditText(this);
        input.setSingleLine(true);
        input.setTextSize(16);
        input.setHint(hint);
        input.setInputType(InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_FLAG_NO_SUGGESTIONS);
        parent.addView(input, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, dp(54)));
        return input;
    }

    private void validateAndShow() {
        try {
            SettingsValues values = readAndValidate();
            resultText.setText(values.asText());
            resultText.setTextColor(ink);
        } catch (IllegalArgumentException ex) {
            resultText.setText(ex.getMessage());
            resultText.setTextColor(Color.rgb(170, 45, 45));
        }
    }

    private void copySettings() {
        try {
            SettingsValues values = readAndValidate();
            ClipboardManager clipboard = (ClipboardManager) getSystemService(CLIPBOARD_SERVICE);
            clipboard.setPrimaryClip(ClipData.newPlainText("Wi-Fi IP settings", values.asText()));
            resultText.setText(values.asText());
            resultText.setTextColor(ink);
            Toast.makeText(this, "Settings copied", Toast.LENGTH_SHORT).show();
        } catch (IllegalArgumentException ex) {
            resultText.setText(ex.getMessage());
            resultText.setTextColor(Color.rgb(170, 45, 45));
        }
    }

    private SettingsValues readAndValidate() {
        String address = parseIpv4(addressInput.getText().toString(), "IP address");
        int prefix = parsePrefix(maskInput.getText().toString());
        String gateway = parseIpv4(gatewayInput.getText().toString(), "Gateway");
        String dns1 = parseIpv4(dns1Input.getText().toString(), "Preferred DNS");
        String dns2 = dns2Input.getText().toString().trim();
        if (!dns2.isEmpty()) {
            dns2 = parseIpv4(dns2, "Alternate DNS");
        }
        return new SettingsValues(address, prefix, gateway, dns1, dns2);
    }

    private String parseIpv4(String value, String label) {
        String[] parts = value.trim().split("\\.", -1);
        if (parts.length != 4) {
            throw new IllegalArgumentException(label + " must be a valid IPv4 address.");
        }

        StringBuilder normalized = new StringBuilder();
        for (int i = 0; i < parts.length; i++) {
            String part = parts[i];
            if (!part.matches("[0-9]{1,3}")) {
                throw new IllegalArgumentException(label + " must be a valid IPv4 address.");
            }
            int octet = Integer.parseInt(part);
            if (octet > 255) {
                throw new IllegalArgumentException(label + " must be a valid IPv4 address.");
            }
            if (i > 0) {
                normalized.append('.');
            }
            normalized.append(octet);
        }
        return normalized.toString();
    }

    private int parsePrefix(String value) {
        String input = value.trim();
        if (input.matches("[0-9]{1,2}")) {
            int prefix = Integer.parseInt(input);
            if (prefix >= 1 && prefix <= 32) {
                return prefix;
            }
            throw new IllegalArgumentException("Prefix length must be between 1 and 32.");
        }

        String mask = parseIpv4(input, "Subnet mask");
        String[] parts = mask.split("\\.");
        int prefix = 0;
        boolean foundZero = false;
        for (String part : parts) {
            int octet = Integer.parseInt(part);
            for (int bit = 7; bit >= 0; bit--) {
                boolean set = (octet & (1 << bit)) != 0;
                if (set && foundZero) {
                    throw new IllegalArgumentException("Subnet mask bits must be contiguous.");
                }
                if (set) {
                    prefix++;
                } else {
                    foundZero = true;
                }
            }
        }
        if (prefix == 0) {
            throw new IllegalArgumentException("Subnet mask cannot be 0.0.0.0.");
        }
        return prefix;
    }

    private void openWifiSettings() {
        try {
            startActivity(new Intent(Settings.ACTION_WIFI_SETTINGS));
        } catch (ActivityNotFoundException ex) {
            Toast.makeText(this, "Could not open Wi-Fi settings on this device.", Toast.LENGTH_LONG).show();
        }
    }

    private TextView text(String value, int size, boolean bold) {
        TextView view = new TextView(this);
        view.setText(value);
        view.setTextSize(size);
        view.setTextColor(ink);
        if (bold) {
            view.setTypeface(Typeface.DEFAULT, Typeface.BOLD);
        }
        return view;
    }

    private Button button(String label) {
        Button button = new Button(this);
        button.setText(label);
        return button;
    }

    private LinearLayout.LayoutParams buttonLayout() {
        LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT);
        params.topMargin = dp(8);
        return params;
    }

    private void addSpace(LinearLayout parent, android.view.View view, int bottomDp) {
        LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT);
        params.bottomMargin = dp(bottomDp);
        parent.addView(view, params);
    }

    private int dp(int value) {
        return Math.round(value * getResources().getDisplayMetrics().density);
    }

    private static final class SettingsValues {
        private final String address;
        private final int prefix;
        private final String gateway;
        private final String dns1;
        private final String dns2;

        private SettingsValues(String address, int prefix, String gateway, String dns1, String dns2) {
            this.address = address;
            this.prefix = prefix;
            this.gateway = gateway;
            this.dns1 = dns1;
            this.dns2 = dns2;
        }

        private String asText() {
            String result = "IP address: " + address
                    + "\nNetwork prefix length: " + prefix
                    + "\nGateway: " + gateway
                    + "\nPreferred DNS: " + dns1;
            if (!dns2.isEmpty()) {
                result += "\nAlternate DNS: " + dns2;
            }
            return result;
        }
    }
}
