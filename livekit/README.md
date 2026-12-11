# Live meetings: what to run

1. **LiveKit server** (the media server, Apache 2.0). Either
   - `docker compose -f livekit/docker-compose.yml up`, or
   - download the `livekit-server` binary and run `livekit-server --config livekit/livekit.yaml --node-ip 127.0.0.1`.
2. **Browser SDK**: put `livekit-client.umd.js` (npm package `livekit-client`, file `dist/`) in
   `TalkifySite.Web/wwwroot/talkify/js/vendor/`. The room page shows a clear message while it is missing.
3. Key and secret live in `TalkifySite.Web/appsettings.json` → `LiveKit` and must match `livekit.yaml`.
   In production keep the secret out of the repository (user secrets or an environment variable `LiveKit__ApiSecret`).

Plan limits (per host): `Meetings:FreeCapacity` / `Meetings:FreeMaxMinutes` for users without a paid plan;
a paid plan takes its capacity from `PlanItem.CountOfUsers` and has no time limit. A host's plan is read from `UserPlans`
(no active row = free). Nothing writes `UserPlans` yet: the checkout/payment flow has to create a row when a plan is bought.

## Windows without Docker
`livekit-server.exe` (v1.14.0, from github.com/livekit/livekit/releases) sits in this folder (git-ignored). From the solution folder:
`.\livekit\livekit-server.exe --config .\livekit\livekit.yaml` (no `--node-ip`: forcing 127.0.0.1 makes the browser fail with "could not establish pc connection")
