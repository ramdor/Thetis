# VAC routing in Thetis

Open **Setup → Audio → VAC routing**. The original VAC1 and VAC2 tabs still set up their devices, levels, clock matching and IQ options. A profile with no routing data uses those original settings and automatic transmit selection.

## Send audio to another application

1. Choose **Add**, give the cable a name and leave **Direction** on **Output**.
2. Select the driver and the playback device that feeds the other application. Choose a sample rate the device supports. This connects to an installed audio device. It does not install a Windows cable driver.
3. On **Sources**, choose **RX**, **TX**, **Both** or **Off** for each source. Select **Enable** and press **OK**.
4. In the other application select the corresponding recording device. Use **Statistics** to check the clock ratio and buffer counters if the audio breaks up.

For a stream, try RX1 main on RX, RX2 on RX and TX MON on TX. For a decoder, start with RX1 main alone. Several cables can listen to the same source. Reduce gains when combining sources to leave headroom.

For RX1 in the left channel and RX2 in the right, choose Mono on both rows and pan RX1 to −100 and RX2 to +100. Left and Right select one channel of the source and duplicate it before panning. Swap exchanges the two channels.

**VAC1 and VAC2** keep automatic routing unless you select **Use custom routing** in the cable editor. Their original IQ switches take priority. VAC3 to VAC16 can use Output, Input or Duplex. For IQ select RX1 IQ or RX2 IQ in Devices and use a stereo device that supports the required rate. IQ cannot be mixed with audio.

To restore automatic routing, select **VAC1** or **VAC2** on the **VAC routing** tab and click **Reset to defaults**. Confirming clears that cable’s custom source settings, including gain, pan and channel choices. It keeps the cable name, device settings, latency, transmit input and all other cables unchanged.

## Choose sources carefully

- RX1 main and RX1 sub are separate. RX2 requires the second receiver.
- TX MON takes the transmit monitor audio independently of the main MON button. The CW tone is also available separately when the radio generates a sidetone. Mixing both can double the sidetone.
- Mic takes the microphone or ASIO input before transmit processing. TX input follows input selection, including TCI and playback, before VOX and transmit DSP. Both can carry speech during receive, even if you are not transmitting. Use TX only if you want audio only during transmit.
- Speakers takes the main software mix. Avoid adding its sources twice.
- Never loop a cable's output back into its own transmit input.

## Transmit and profiles

**Automatic** keeps the existing VAC1, VAC2 and split rules. **Microphone / ASIO** selects the local input. Select an enabled Input or Duplex cable to use its audio instead. Only one VAC supplies transmit audio. If the selected cable is enabled but fails to open or disconnects, its transmit input goes silent, including in Automatic. With the mic muted, only a running, selected cable can trigger VOX. TCI transmit audio, playback and the configured PTT bypass rules still apply. Check the TX source and levels before keying.

Edit routing in receive. **Duplicate** creates a disabled copy, including device and clock settings from the original VAC tabs. For an automatic cable the copy takes the current split and monitor settings and ignores any old custom paths. VAC1 uses the saved TX monitor level even when you duplicate it in receive. Review these fixed settings before enabling it. Changes to levels, pan and source gates on a custom route keep its device open. Removing a cable leaves the other numbers unchanged. Select a different transmit source before removing the selected cable. The routing layout is saved in the database and included when you save a TX profile. Restarting Thetis or cancelling Setup keeps the last saved routing. Loading a different TX profile recalls its layout. A profile saved before VAC routing was added returns to automatic VAC1 and VAC2 operation.

During transmit, Thetis blocks TCI cable changes and TX profile changes that would switch VAC settings, including forced clock ratios or IQ swap. A TCI client needs TX_PTT permission to recall a profile that changes VAC settings, including those on the original VAC1 and VAC2 tabs. Database imports bring across the saved routing layout when present. Importing an older database without that layout keeps your current routing.

Start with the default clock settings. For long device periods or very small blocks, the editor shows the minimum feed-forward window. Thetis raises any smaller value in a saved custom cable when loading it. This window controls the clock estimate and does not add an audio buffer. The four latency values use −1 for the driver's default. Lower settings can reduce delay if the device and PC keep up. If audio stops arriving long enough to upset clock matching, the affected path sends silence and resumes when audio returns.

In **Statistics**, the Driver row shows glitches reported by PortAudio. The Routing row counts skipped reads under Underflows and skipped writes under Overflows. These can occur during a live edit or when a source stops sending audio. The source rows show clock matching and buffer counters. A counter that keeps increasing during steady audio can indicate a buffer problem. If a cable shows **Disconnected**, check the device and switch the cable off and back on. The maximum of 16 slots does not guarantee that a driver will open 16 simultaneous streams.

## Control

- CAT uses one-based numbers. Query VAC3 with `ZZYD03;`, enable it with `ZZYD031;` and disable it with `ZZYD030;`. The response to a query reports the enable setting. Unconfigured slots return an error.
- TCI uses zero-based numbers, so `line_out_start:2;` and `line_out_stop:2;` control VAC3. Existing listening permission applies. New transmit-capable or microphone routes also require transmit permission.
- MIDI and Andromeda offer on/off actions for VAC3 through VAC16. Set up each cable in Thetis before assigning an action.

## Check the audio path offline

After an x64 build, open an x64 Visual Studio developer shell at the repository root and run
`python "Project Files/Source/Thetis.Tests/VAC/run.py" Release`. Use `Debug` for a Debug build. The native test uses `/Od` for Debug and `/O2` for Release.

The tests use the built WDSP library and simulated devices. Checks include database imports, profile changes, split, VOX, device loss and recovery, stalled RX and TX clocks, edits during callbacks, clock settings, switching paired sources and independent DSP and device callbacks. The impulse tests compare RX and TX peak positions with the pre-rework values at 48 kHz. Each delta should be zero. Five 31-second tests compare every RX and TX sample against the original VAC path at 44.1, 48 and 96 kHz, including clock differences of ±100 ppm. The timing tests measure how often four or 16 simulated callbacks together take longer than the block period with all eight sources enabled. A final stress test disables clock sharing for 128 independent output paths. Use `--strict-timing` after the build name to fail on any missed deadline in the normal routing tests. The independent 128-path stress test is diagnostic only. The result depends on CPU load and scheduling. It does not measure driver buffering or radio round-trip delay.
