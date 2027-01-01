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
