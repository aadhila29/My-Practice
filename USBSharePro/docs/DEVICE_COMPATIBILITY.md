# USB Share Pro — device compatibility strategy

The product target is broad USB redirection, but "all USB devices" cannot be promised as universal plug-and-play. Windows drivers, device classes, transfer types, timing, licensing, and hardware-specific behavior affect compatibility.

## Planned support matrix

| Device family | Typical access model | Engineering notes |
|---|---|---|
| USB mass storage | Whole-device redirection or network file share | Whole-device redirection can conflict with local mounts; enforce exclusive ownership and safe detach. |
| Android phones | MTP/PTP, ADB, or full USB redirection | MTP is not a normal disk; ADB requires user authorization; bootloader/service modes need device-specific testing. |
| iPhone/iPad | Apple Mobile Device USB stack / supported Apple services | Requires Apple driver stack and compatibility testing; not equivalent to generic storage. |
| USB-to-serial (FT232 etc.) | Generic USB redirection or serial-port forwarding | Serial forwarding may be more reliable for COM-port workflows, but is not identical to full USB redirection. |
| HID devices | HID-level forwarding or USB redirection | Keyboard/mouse redirection carries security risk; require explicit consent and block sensitive devices by default. |
| Printers/scanners/webcams | Generic redirection where supported | Isochronous transfers and timing-sensitive streams need careful latency and bandwidth handling. |
| Bluetooth/Wi-Fi dongles | Full USB redirection | Radio firmware, host driver behavior and regulatory constraints remain device-specific. |
| Security/licensing dongles | Full USB redirection if permitted | Some devices use anti-tamper, timing, or licensing protections; test individually and respect vendor terms. |

## Development phases

1. **Control plane (current foundation):** manual IP, TLS, pinned host certificate, one-time pairing code, host/client commands.
2. **Device discovery:** enumerate PnP devices and descriptors; show VID/PID, interface class, serial (where available), manufacturer, and friendly name. Do not expose sensitive serials in logs by default.
3. **Host data plane:** capture selected devices through a dedicated, signed driver/service. Use explicit allowlists and exclusive device claims.
4. **Client virtual bus:** create remote device nodes and forward USB requests with bounded queues, timeouts, cancellation, reconnect, and unplug handling.
5. **Class-specific validation:** test storage, MTP/ADB, Apple stack, serial, HID, isochronous peripherals, and dongles separately.
6. **Security and release:** device-level consent, pairing revocation, least privilege, driver signing, installer rollback, diagnostics, and security review.

## Important
The current project has a functional UI for manual-IP TLS pairing and a driver interface, but no kernel driver or USB data forwarding implementation. The current host adapter intentionally returns an empty device list and rejects export commands. Do not install unofficial kernel drivers or disable Windows security protections to experiment.
