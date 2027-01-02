# SDK development log

## 2026-12-30 - SDK 1.2.3: facial influence keying and complete manual expression poses

- Version review: 1.2.2 -> 1.2.3, one final-component increment for the shared facial animation changes, following the user-directed numbering convention.
- Added validated, frame-snapped influence key insertion that preserves other keys, checks locked relationships before mutation, writes both directions and establishes a neutral origin.
- Layer composition accepts transient influence-channel overrides for live authoring without modifying stored animation. Existing nonrecursive influence composition remains intact.
- Manual Face Expression definitions include lower-face controls; automatic UpperFaceAuthoring speech-preserving presets are unchanged. Added paired ear-raise definitions supported by the installed MetaHuman DNA.
- LipSync 1.5.9 consumes these APIs. Regression evidence is under Build/Diagnostics/Workspace159, with final verification recorded in the LipSync development log.

- Verification complete: 1,044 authoring/SDK assertions and 412 workspace assertions passed; native ear deformation, influence baking/export and SDK file/assembly/display version 1.2.3.0 verified. Evidence: Build/Diagnostics/Workspace159.

## 2026-12-31 - SDK 1.2.4 connected speech

- Incremented the final component from 1.2.3 to 1.2.4 for English articulation revision 5 and expanded MetaHuman preview bindings. Assembly and file versions are 1.2.4.0.
- The default generator interpolates two targets within AY, AW, EY, OW and OY, prepares the vowel during HH, and times lip contact, lip roll and tongue gestures independently. Vowel stress suffixes fall back to the base mapping. Explicit custom profiles retain their own targets.
- Added tongueTipUp, tongueDown and tongueOut alongside tongueUp. The 18 source channels map through the preview and export pipeline. Regeneration retains authored and locked curves. Existing phoneme and word times remain authoritative.
- LipSync 1.7.3 x86 Release verified the SDK file, assembly, About and status versions. The speech and editor suite passed 1,018 assertions. Vitiate verification covered all 369 phone intervals with Directions off. Evidence is in Build/Diagnostics/Speech173.

## 2026-12-31 - SDK 1.2.5 labiodental release

- Incremented the final component from 1.2.4 to 1.2.5 for English articulation revision 6. File, assembly and product metadata verified as 1.2.5.0, with SDK 1.2.5 in LipSync About and status.
- F and V tuck the lower lip against slightly exposed upper incisors. Added upperTeethDown and lowerLipRollOut, mapped to teethDownU and both lower-lip roll-out controls. The teeth clear first. A brief outward return fits within the next vowel and is omitted before consonants and silence. Aligned intervals are preserved.
- Verified all nine Vitiate F/V contacts and releases, including short vowels. Evidence is in Build/Diagnostics/Contact174.

## 2026-12-31 - SDK 1.2.6 interdental speech

- Incremented the final component from 1.2.5 to 1.2.6 for English articulation revision 7. Verified assembly, file and product metadata 1.2.6.0 and SDK 1.2.6 in LipSync About and status.
- TH and DH now coordinate tongue narrowing, forward reach and tip height with the jaw and upper incisors. Withdrawal is bounded by the next vowel duration and shortens before a stop. Labiodental contacts and lip closure limit tongue advance. Added the tongueNarrow preview and export binding.
- Verified all ten Vitiate interdental contacts and withdrawals along with the nine F/V events. Original audio, phonemes and script timings were preserved. Evidence is under Build/Diagnostics/Interdental175.
- Final tuning within 1.2.6 reduced the peak tongueOut weight from 0.42 to 0.32 after full profile wireframe inspection. The tip stays inside the lip outline on the preview rig. Rechecked all ten TH/DH withdrawals and nine F/V contacts on the regenerated Speech Only project with Directions off.

## 2026-12-31 - SDK 1.2.7 lip coverage and dental clearance

- Incremented the final component from 1.2.6 to 1.2.7 for English articulation revision 8. File, assembly and product metadata are 1.2.7.0. LipSync About and status show SDK 1.2.7.
- Added lowerLipUp, cornerNarrow and tongueThin to speech and MetaHuman mappings. Round vowels progressively lift and curl the lip. F/V now settle into a 0.68 bite and 0.075 upper tooth descent. The contact envelope still limits overlapping vowels, with a separate rebound into vowels.
- TH/DH prepare a flatter tongue, leave room between the incisors and limit tip reach to 0.20. The jaw stays open during retraction. Calibrated on the supplied preview DNA. The generator uses calibrated poses. Other rigs need their own clearance review.
- Checked 89 matching speech frames at all four mesh levels, including all 71 with positive tongue advance. No anterior tongue-tooth intersections detected in the revised sample. The geometry check excluded shared attachment vertices. The diagnostic mesh probe was removed before the final build. Saved evidence in Build/Diagnostics/LipCoverage176.

## 2026-12-31 - SDK 1.2.8 connected speech and lip placement

- Incremented the final component from 1.2.7 to 1.2.8 for articulation revision 9. Assembly, product and file versions are 1.2.8.0.
- Added lowerLipPush and symmetric MetaHuman mouthLipsPushDL/R targets. During F/V the lower rim moves forward without increasing the peak lip bite or upper tooth descent. The lip releases earlier before contiguous TH/DH.
- Eased the tongue through interdental onset, extended withdrawal into vowels and gave other tip contacts a longer preparation and release. Incisor clearance leads tongue advance and holds the tip up during withdrawal. Timing is derived from surrounding phones without changing the recording clock.
- Vitiate Speech Only kept all 369 phoneme timings and 11 inactive direction cues. No anterior tooth and tongue intersections detected across 90 frames of tongue advance on each of the four mesh levels, excluding shared attachment vertices. Both profile views kept the visible tip behind the lower lip. See Build/Diagnostics/LipTransition177.

## 2027-01-01 - SDK 1.2.9 lateral articulation

- Incremented the final component from 1.2.8 to 1.2.9 for English articulation revision 10. Assembly, product and file versions are 1.2.9.0.
- L prepares the tongue tip through the preceding vowel. The jaw, tongue body, narrowing and thinning follow the same gesture. The tip lifts behind the upper teeth with no tongueOut target. The following vowel bounds the release, and a closing jaw limits the lift.
- SmoothStep key reduction now checks both linear and actual interpolated errors against the requested tolerance. This prevents fitting from introducing a second acceleration on the downward L stroke. Existing locked and manual tracks retain their original keys.
- Checked the exported 60 fps Vitiate performance with Directions off. The maximum tip control step in the AE-L-AH sequence fell from 0.4141 to 0.1259 on ascent and from 0.3392 to 0.2305 on descent. See Build/Diagnostics/TongueL178 for the rendered views and mesh sections.
- At all four mesh detail levels, no anterior tongue and tooth intersections were found in the 61 frames of L or the 90 frames with forward tongue extension. Existing intersections remain on some neighboring non-L frames. The test covers 223 sampled frames per level, excluding shared attachment vertices.

## 2027-01-01 - SDK 1.2.10 connected speech, dental clearance and rounded vowels

- Incremented the final component from 1.2.9 to 1.2.10 for English articulation revision 11. File, product and assembly versions are 1.2.10.0.
- Coordinate tongue height, width and tip support with the jaw, closures and open vowels. T, D and N use a less crowded pose. At full intensity the resting tongue body is supported at 0.020 inside the closed mouth. This is intentional because the neutral pose intersects the side teeth on the finest preview mesh. Zero intensity retains zero lift.
- For longer TH or DH before T or D, establish the tip, reduce the mouth opening and retract before the stop. Short TH and DH into vowels keep the previous reach. For EH-R-Z or EH-R-S within a word, hold the opening through R before easing into the final consonant. OW progressively narrows the corners and releases more gradually into a pause. AO uses a softer corner shape.
- Changes apply to the built-in English generator. Existing authored curves are preserved on regeneration. Custom profiles keep their own targets. The calibration is based on the supplied Vitiate preview rig and does not guarantee clearance on other characters or manual poses.
- Checked all 3,143 samples on the 60 Hz clock for the 52.365 s saved Vitiate clip. The baked mouth tracks matched the project preview. The anterior mesh scan found zero tongue-tooth triangle intersections at each of four detail levels, excluding shared attachment vertices and the back of the mouth. Results apply to these samples, not arbitrary subframes.

## 2027-01-01 - SDK 1.3.0 English tongue transitions and lip timing

- Incremented the middle component from 1.2.10 to 1.3.0 and reset the final component after .10 for articulation revision 12. File, product and assembly versions are 1.3.0.0.
- During a sustained TH or DH before D or T, begin lifting the tip while it retracts, then finish the lift just inside the stop. The timing follows adjacent phonemes across word boundaries.
- Ease M, P and B into full contact using the available preceding sound. Reduce pressure and upper lip compression in the built-in closed pose, release pressure ahead of separation and let M reopen over up to 90 ms into K or G. Avoid applying the same closure twice to the jaw.
- Tested generated speech at 24, 30, 60 and 120 fps. On Vitiate at 60 Hz the largest single-frame tongue tip lift change across TH to D decreased from 0.270 to 0.138. The peak lip closure change on "him" decreased from 0.926 to 0.274 and the release into K from 0.493 to 0.275. Both M sounds in "let him come" reach full closure.
- The saved preview and export have matching mouth, jaw, tongue and tooth keys. The anterior triangle scan found no tongue-tooth intersections at any of 3,143 samples on each of four mesh levels. The check excludes shared attachment vertices, the back of the mouth and motion between samples.

## 2027-01-01 - SDK 1.3.1 connected English syllables

- Incremented the final component from 1.3.0 to 1.3.1 for articulation revision 13. Assembly, file and product versions are 1.3.1.0.
- Shape adjacent phones within the same word. IH or IX before N spreads the lips briefly and eases the tongue tip upward. T-R-UW starts rounding during the consonants, then releases toward D while the tongue rises. Sustained D-ER or D-AXR opens the jaw after the stop, supports the lower lip and eases into a pause. Short ER stays reduced. Caller-supplied profiles retain their own targets.
- Checked the saved 60 Hz Vitiate curves. Frames 318, 344 and 360 have jaw openings of 0.310, 0.220 and 0.435. Upper lip funnel above 0.60 lasts six samples instead of two during TR-UW. The peak frame-to-frame closure change at the end of ER decreased from 0.789 to 0.214.
- Checked other IH-N transitions in "dominions", "in" and "even" and the reduced ER in "understand". Curve fitting also changes the lip stretch before the first IH by less than 0.0015 at frames 312-314. The saved mouth curves match the exported rig keys. No anterior tongue-tooth triangle intersections were detected in 3,143 samples at each of four detail levels, excluding shared attachment vertices.

## 2027-01-01 - SDK 1.3.2 tongue preparation through a short pause

- Incremented the final component from 1.3.1 to 1.3.2 for English articulation revision 14. File, assembly and product versions are 1.3.2.0.
- Keep the tongue supported and the lips slightly apart as ER or AXR releases across a brief gap into TH or DH. Prepare the tongue behind the teeth while the jaw opens. The pause handling fades out by 275 ms and respects zero preparation, intervening unknown phonemes and custom profiles.
- For a dental consonant, short vowel and T in one word, use a shallower reach and begin withdrawing earlier. Lift the tip gradually into T. For T followed by D-EH, ease the tip down as the jaw opens.
- On Vitiate's first "that", peak 60 Hz forward and backward steps in tongueOut dropped by 30% and 26%. The largest change in tongueTipUp during the lift into T decreased from 0.303 to 0.146. Retraction finishes by frame 389. The D release step decreased from 0.243 to 0.165. The sustained opening in "dares" is unchanged.
- Checked both occurrences of "that". No anterior tongue-tooth triangle intersections were detected at any of 3,143 samples across each of four detail levels, excluding shared attachment vertices. This covers the sampled preview poses on this character.

## 2027-01-01 - SDK 1.3.3 vowel entries and nasal contacts

- Incremented the final component from 1.3.2 to 1.3.3 for English articulation revision 15. File, product and assembly versions are 1.3.3.0.
- Across short gaps from Z to EH and T to AH, ease the jaw open and lower the tongue without an extra lip closure. Respect the preparation setting and longer pauses. Keep one tongue contact through EH-N-T and AH/AE-N-D sequences, then release into ER or settle into silence. Ease S-T into AE with a gradual jaw opening and tongue descent.
- Support the lower lip during the vowel and nasal. An earlier version let the outward curl overlap the release from B in "abandoned" at frame 1816. Blend the two curl directions and allow time for a preceding D to release before a second N-D.
- In Vitiate at 60 Hz, the maximum frame-to-frame tongueTipUp change decreased from 0.055 to 0.031 for Z to EH, 0.340 to 0.133 into N and 0.256 to 0.121 on the release from T. The largest jaw step opening into "stand" decreased from 0.182 to 0.083. Its peak opening remains 0.68.
- Changes to sampled mouth curves were confined to frames 432-458, 1639-1660, 1666-1705 and 1814-1844. The final anterior tongue-tooth scan found no intersections at 3,143 samples on each of four detail levels. The scan excludes shared attachment vertices, the back of the mouth and arbitrary subframes.

## 2027-01-01 - SDK 1.3.4 connected speech and tongue travel

- Incremented the final component from 1.3.3 to 1.3.4 for English articulation revision 16. Verified file, product and assembly versions at 1.3.4.0.
- Blend the release of ER across a word boundary into S, then open through IH before advancing the tongue for TH. Retain the smaller held TH and the withdrawal for D. Preserve the brief IY before a lip closure in "republic". Keep resting tongue support during slow openings to clear a fine-mesh contact at frame 1848.
- Ease the V release, IY-TH-IH, the change from IY to rounded W, the N lift, the seal and release at P and the final ST before a pause. These rules apply to matching English sounds in other scripts. In Vitiate, changed samples fall within frames 454-485, 1846-1987 and 2942-2951 (EH-S in "yes").
- At 60 Hz, the largest step in tongueUp over frames 456-464 fell from 0.0216 to 0.0177 and jawOpen from 0.0655 to 0.0365. Peak tongueOut steps fell 41% into TH in "Sith" and 38% into TH in "everything". The lip seal stayed complete at frames 1941-1945.
- The final scan found no anterior tongue-tooth intersections in 3,143 samples on each of four mesh levels. It excludes shared attachment vertices, posterior geometry and arbitrary subframes. The sampled side sections kept the tongue behind the outer lip rims over frames 475-493 and 1874-1891.

## 2027-01-01 - SDK 1.3.5 scripted Hmph recovery

- Incremented the final component from 1.3.4 to 1.3.5 for English articulation revision 17 and pause analysis. Verified file, product and assembly versions at 1.3.5.0.
- Inspect interior aligned pauses for a noisy breath followed by a short voiced pulse. Only split a pause into HH and M when a matching cue appears between the same speaker's surrounding words. Flag unscripted candidates for review. Leave hand-timed silence and neighbouring words intact. This heuristic targets a particular breath and hum pattern and can miss quieter or different performances.
- Use a narrow opening, soft lip pressure and gradual release for isolated HH-M in "hmph". The tongue remains supported and the lower lip avoids an F bite. Tests cover 24, 30, 60 and 120 Hz, a silent gap, breath alone, a different speaker, a manual pause and repeated detection.
- Kreia's original 153 aligned words and 556 non-silent phones retained their timings. Mouth control changes were confined to frames 778-796 at 60 Hz. No anterior tongue-tooth intersections were found in the 37 sampled frames around the gesture at any of four mesh levels.

## 2027-01-01 - SDK 1.3.6 connected phrases and rounded vowel releases

- Incremented the final component from 1.3.5 to 1.3.6 for English articulation revision 18. Verified file, product and assembly metadata at 1.3.6.0.
- Use one jaw opening for phrases beginning with a vowel. Prepare M, B and P from the previous sound's actual mouth opening. Let sustained phrase endings ease into rest, retaining the existing Z to EH, ER to DH and stop contacts. Blend short HH-UW, Y-UW, UW-HH, AE-V and W approaches. Carry AW into EH over pauses up to 90 ms when the lead covers the pause plus 15 ms.
- On Kreia, peak frame-to-frame lip closure went from 1.000 to 0.236 in "you, my" and "not by". Peak rounding change went from 0.556 to 0.183 in "now, Exile" and 0.412 to 0.264 in "those who have". The peak tongue tip release step fell from 0.576 to 0.234 in "wound".
- Blending IY into AE before M cleared an existing tongue and tooth intersection at frame 349 of "the ambitions" on LOD 4. No anterior tongue-tooth intersections detected at 3,938 Kreia and 3,143 Vitiate samples on each of four levels. The scan excludes shared attachment vertices, posterior geometry and arbitrary subframes.

## 2027-01-01 - SDK 1.3.7 speech gestures and voiced releases

- Incremented the final component from 1.3.6 to 1.3.7 for English articulation revision 19 and audio-based final L timing. Verified assembly, product and file metadata at 1.3.7.0.
- Carry a short B opening into IH-L, release the tongue earlier before L to F/V contact and preserve airflow through a sustained AH-S before a pause. For isolated Hmph, open on the breath, lift and retract the tongue, close on M and relax lip pressure without reopening. Kreia's peak jaw control changed from 0.103 to 0.255, minimum lip closure from 0.531 to 0.059 and peak tip lift from zero to 0.311.
- Blend AY into EH over brief pauses. Inspect the audio after a short automatic word-final AY-L for a sustained, fading tail before moving the L/SIL boundary. Exclude manual and estimated intervals. Ease the jaw under a sustained lateral. The first Exile ended at 27.54 s instead of 27.22 s. The second stayed at 60.12 s.
- Verified the regenerated curves against the 60 Hz rig samples. Found no anterior tongue-tooth intersections across 3,938 samples at each of four detail levels (3,549 distinct poses). This scan excludes shared attachment vertices, posterior geometry and arbitrary subframes.

## 2027-01-01 - SDK 1.3.8 Mandalore speech transitions

- Incremented the final component from 1.3.7 to 1.3.8 for English articulation revision 20. The generator uses phoneme context and durations without requiring a character name, word list or clip offsets.
- Share the P release with short R-AA and AH-L sequences. Hand the lower lip from V to M while retaining full closure. Ease the jaw on M-AE-N-D and on the final ER-D release. Prepare the tip through AH into N and R into D before OW.
- Round once through L-AW-S and carry S into AO across a pause shorter than 90 ms when the lead allows another 20 ms. This removed the brief closure before Ordo.
- Compared with revision 19 at 60 Hz, the largest single-frame jaw change during the Telos glide fell from 0.242 to 0.102. Tip lift steps fell from 0.420 to 0.201 in Dxun and from 0.571 to 0.263 and 0.391 to 0.191 in the two Mandalorians endings. The largest P release step fell from 0.645 to 0.378 in promise and from 0.626 to 0.382 in people.
- No anterior tongue-tooth intersections were found across 2,788 samples at each of four detail levels. The previous engine had one at frame 2044 at the highest detail level. Also checked the 17 changed Kreia and 24 changed Vitiate samples across four levels. The scan excludes shared attachments, posterior geometry and arbitrary subframes.

## 2027-01-01 - SDK 1.3.9 Mandalore connected vowels

- Incremented the final component from 1.3.8 to 1.3.9 for English articulation revision 21.
- Ease the lower lip away from F and V. Blend the two AW openings across N-D in "found out". Prepare T and N during the preceding short vowels in "whatever" and "wants". Reduce dental reach from T to DH and let a final W-AO-R release into a long pause. The changes use sound sequences and available durations without modifying alignment.
- On the Mandalore clip at 60 Hz, the largest jaw step from D to AW went from 0.274 to 0.152. The T to DH tongue extension step went from 0.113 to 0.079. The tip lift step in "wants" went from 0.483 to 0.243 and the final lip closure step in "war" went from 0.506 to 0.243.
- Scanned the front tongue and teeth at each of four levels of detail. No intersections found in 2,788 Mandalore samples, 107 changed Kreia poses or 7 changed Vitiate poses. Shared attachment vertices and posterior geometry are excluded.

## 2027-01-01 - SDK 1.3.10 connected consonants and voiced endings

- Incremented the final component from 1.3.9 to 1.3.10 for English articulation revision 22.
- Ease into initial DH-EH-N and limit the tongue reach for a short DH following D. Share lip preparation across ND-M and the vowel transitions in *he'll*, *you'll*, *know where*, *find* and *give it one*. Start the tongue lift through brief vowels in *ready to* and *it one*. Finish M-IY and W-AH-N in the following long pause.
- In the Mandalore 60 Hz samples, the largest single-frame change in tongue extension in *find the* fell from 0.133 to 0.071. The lip closure step in *find me* fell from 0.620 to 0.299. The rounding step in *it one* fell from 0.385 to 0.204.
- The anterior tongue and teeth scan found zero intersections at four detail levels on all 2,788 Mandalore samples and 1,680 quarter-frame samples across both passages. Changed Kreia and Vitiate poses also passed. The scan excludes shared attachment vertices and posterior geometry.

## 2027-01-01 - SDK 1.4.0 rapid speech and final consonant releases

- Advanced 1.3.10 to 1.4.0 for English articulation revision 23. The user-directed rollover increments the middle component after .10 and resets the final component to zero.
- Let the tongue retract from TH before lifting for L. Keep the preceding N contact through the start of a brief IH-N. Coordinate M and B across short vowels and NG, prepare rounding through Y and W and finish voiced and fricative releases in the available pause. Keep the tongue supported as DH and final V release.
- Relative to revision 22, the largest single-frame tip change fell from 0.629 to 0.325 in *Sith Lords* and 0.550 to 0.143 in *an entire*. The lip closure change in *coming back* fell from 0.616 to 0.373. The final V contact change fell from 0.439 to 0.223 in *alive*.
- At four detail levels the anterior tongue and teeth scan found no intersections in 2,370 Atton samples, 4,200 quarter-frame samples across six passages or the changed samples in Kreia, Vitiate and Mandalore. Shared attachment vertices and posterior geometry are excluded.

## 2027-01-01 - SDK 1.4.1 audible intakes and fast lip releases

- Incremented the final component from 1.4.0 to 1.4.1 for English articulation revision 24.
- Detect isolated, sharp, noisy intakes in the last 600 ms of long pauses before a vowel. Split the character silence into SIL, GASP and SIL without changing the transcript or provider alignment. A short opening yields to the next vowel. The heuristic is deliberately limited to this acoustic pattern and does not classify emotion.
- Improved F/V release into L and short vowels, lip seals across ND-B and P-Y-UW, tongue lifts in K-T-R and UW-T-ER, and the transition from N to DH. The largest single-frame change in lower lip contact fell from 0.455 to 0.242 in *flattened*. The tip step in *worked right* fell from 0.530 to 0.280.
- Atton produced one GASP interval from 20.63 to 20.93 seconds. No intakes were added in Kreia, Vitiate or Mandalore. No anterior tongue and teeth intersections were detected at four detail levels in 2,370 Atton samples, 3,120 quarter-frame samples or the other recordings' changed poses. The scan excludes posterior geometry and shared attachment vertices.

## 2027-01-02 - SDK 1.4.2 - Auto Key origin

- Incremented the final component from 1.4.1 to 1.4.2 so applications can identify individually recorded Auto Keys after saving, reloading or retiming a performance.
- FacialKey.AutoKeyed is optional in project JSON. Only recorded keys write the field. Explicit pose and influence keys, neutral anchors and older files default to false. Track ownership and evaluation are unchanged.
- Verified version 1.4.2.0 in the assembly, file and product metadata and 1.4.2 in LipSync About and status. The editor and authoring suites passed, including explicit and recorded key persistence.

## 2027-01-02 - SDK 1.4.3 - Multi-point speech and source transitions

- Incremented the final component from 1.4.2 to 1.4.3 for persisted custom interpolation points and explicit SmoothVowelEntry control in generation settings.
- Deep copy, validation, comparisons and project snapshots include normalized points and tangent weights. Source generation scales the normalized transition into rising and falling segments and marks its inserted points for replacement on refit. Existing manual and locked curves remain protected.
- Vowel-led phrases use the chosen vowel envelope by default. Opting in restores the previous engine smoothing. Connected sounds share the entry shape, with default SmoothStep unchanged.
- Verified assembly, file and product 1.4.3.0 and LipSync About and status at 1.4.3. Tests covered custom curve sampling, repeated fits, project and animation round trips, undo and redo, selected vowel curves, and opt-in phrase opening velocity at 60 and 120 FPS.
