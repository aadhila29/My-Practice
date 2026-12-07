# USB redirection driver integration

## Current state
The application now has an IP-based TLS host/client control protocol on TCP port **45821**, a host-generated one-time pairing code, and certificate fingerprint pinning. The protocol can request an inventory and start/stop exports through `IUsbRedirectionDriver`.

**The actual USB data plane is not implemented.** `DriverNotInstalledAdapter` is deliberately a safe stub. It does not pretend that a remote USB device is installed locally.

## Why a driver is required
To make a remote USB device appear to Windows as if it were physically attached, the client needs a virtual USB device / bus driver, while the host needs a capture/export component. These components interact with the Windows Plug-and-Play and USB stacks. They must be developed against the Windows Driver Kit (WDK), tested with Driver Verifier and Hardware Lab Kit (HLK) where applicable, and signed according to Microsoft's current driver-signing requirements.

## Integration plan
1. Define the USB device class and supported transfer types (bulk, interrupt, control, isochronous).
2. Implement a host capture driver/service that safely claims only explicitly selected devices.
3. Implement a client virtual-bus driver that creates a remote device node and forwards URBs.
4. Implement a bounded, framed data channel with flow control, reconnect behavior, device removal handling, and strict per-device authorization.
5. Connect the user-mode services to the driver through a documented, access-controlled IPC interface (for example, a named pipe with ACLs).
6. Sign, install, update, and uninstall the driver through a proper installer; never load an unsigned or test driver on a production machine.

## Security notes
- The client must verify the host's SHA-256 certificate fingerprint out-of-band before pairing.
- The pairing code is a second factor, not a substitute for certificate pinning.
- The host currently creates an ephemeral certificate and a one-time code each time it starts. The operator must share both with the client through a trusted channel.
- Restrict TCP 45821 (secure control plane) and TCP 45822 (basic file transfer) to trusted private networks in Windows Firewall. Do not port-forward either port to the public internet.
- The existing basic file-transfer listener is a separate starter feature and is not yet protected by TLS/authentication. Do not use it on untrusted networks.
- Production readiness requires rate limiting, failed-pairing lockouts, persistent certificate/key protection, revocation, protocol version negotiation, audit logging, and a security review.
