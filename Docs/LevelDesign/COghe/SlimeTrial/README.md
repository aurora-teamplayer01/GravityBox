# Slime Trial — 3 màn thử điều khiển trực tiếp (kéo-thả)

Nhánh `claude/slime-physics-trial` (tách từ `NewGraphic` b8b69f03). Yêu cầu: Mrk 19/11/2026, thread Buzz `0a0d672f…`.
Mục tiêu và tiêu chí thử nghiệm: [EXPERIMENT.md](EXPERIMENT.md) (Codex viết, file của Codex). Hồ sơ từng màn:
[S1](S1.md), [S2](S2.md), [S3](S3.md).

Ba màn này **nằm ngoài** campaign 65 màn: không có trong `SpatialOrder`, không ghi save/tiến trình, không DNA,
không mở khóa, không Personality/Intelligence/ProductUI/quảng cáo (definition dùng `ProgressKey = coghe.slime.trial`).

## Điều khiển (một thao tác cho cả 3 màn)

| Mục | Giá trị (runtime `COgheSlimeControl`) |
| --- | --- |
| Thao tác | Chạm bất kỳ đâu trong vùng chơi (không cần chạm vào slime), kéo lùi, thả: slime bật theo hướng ngược với hướng kéo. |
| Vùng chơi | Cả màn hình trừ dải tiêu đề trên và dải nút dưới (`Layout().Play`). Chạm vào nút THỬ LẠI/DỪNG không bao giờ thành cú kéo. |
| Độ kéo → lực | Đo trong mặt phẳng làn chơi (đơn vị mét của phòng 60×80 cm). Kéo < 2,5 cm = huỷ. Lực = (kéo − 2,5)/(20 − 2,5 cm), kẹp 0–100 %. Tốc độ bật = 1,0 → 3,4 m/s tuyến tính theo lực. Kéo quá 20 cm vẫn là 100 %. |
| Khi nào được bật | Chỉ khi thân đang bám (≥ 2 hạt có grip: sàn, kính trần, thùng). Thả khi đang bay: từ chối, thân rung nhẹ, thông báo “Đang bay: chạm vào bề mặt rồi mới bật được”. |
| Bám (Stick) | Dùng nguyên cơ chế bám có sẵn của Motion: chạm kính trần/sàn là dính, kể cả tường và trần; lớp phủ tím (trơn) không bám. Khi chạm đất thêm bộ giảm chấn 0,2 s để lún rồi đứng, không trượt. |
| Phản hồi trước khi thả | Dây kéo tới ngón tay, mũi tên hướng bật (dày theo lực), số %, chuỗi chấm quỹ đạo theo trọng lực thật dừng ở vật cản đầu tiên, thân slime kéo giãn về phía ngón tay. Quỹ đạo **không** vẽ gió của quạt (S3). |
| Kéo ra ngoài (30/11/2026) | Bắt đầu trong vùng chơi thì giữ cú kéo đến khi thả, kể cả ngoài vùng chơi hoặc trên hàng nút. Hướng/lực theo vị trí thả, vẫn giới hạn lực tối đa. Thả trên nút không kích hoạt nút; bắt đầu chạm trên nút không tạo cú kéo. |
| Huỷ | DỪNG, mất focus/app pause, THỬ LẠI, đổi màn, touch bị huỷ: xoá sạch trạng thái kéo, không bật. Kéo quá ngắn vẫn không bật. |
| Không phụ thuộc FPS | Input chỉ ghi vector kéo; cú bật áp vào bước vật lý cố định kế tiếp (120 Hz). Test: vận tốc bật ở 60 và 30 fps trùng tới 1e-4 m/s. |
| Thất bại | Chạm laser (S2), văng ra ngoài hộp/xuyên kính, NaN → thông báo + THỬ LẠI. THỬ LẠI khôi phục thùng, nút, laser, quạt, cửa chớp, thân và trạng thái kéo. |

## Cách chạy

- iPhone/iPad: `bash Tools/build-venom-ios.sh --slime-trial` xuất riêng S1–S8 vào
  `Builds/SlimeTrial/iOS`. Cung cấp `COGHE_IOS_TEAM` và `COGHE_IOS_DEVICE` theo
  [hướng dẫn iOS](../../../COGHE_IOS_PLAYTEST.md) để ký, cài và mở trên thiết bị.
  App tên **Slime Trial**, bundle `com.gravityboxlab.venom.slimetrial`, cài song song
  với Alien Pet để giữ dữ liệu game chính. Có thể chọn các màn trên HUD.
- Slime Compare trên iPhone (30/11/2026): `bash Tools/build-venom-ios.sh --slime-compare`
  dùng đúng thứ tự build so sánh Android: S1–S8, rồi T1/T2/T3/T5 (12 scene).
  Tên app **Slime Compare**, giữ bundle iOS `com.gravityboxlab.venom.slimetrial`
  để cập nhật app Slime Trial đã cài, không chiếm thêm suất ký miễn phí.
  Builder khôi phục definition sau khi export; không sinh lại level.
  Không dùng `--native-only` khi đổi giữa Trial và Compare vì dùng chung thư mục xuất.
- So sánh với điều khiển cũ trên iPhone: dùng `bash Tools/build-venom-ios.sh --spatial-comparison`
  (cùng biến team/device). Xuất campaign Spatial có sẵn, tên **Alien Pet Classic**,
  bundle `com.gravityboxlab.venom.classictrial`. App so sánh có tiến trình riêng, không
  sao chép hay ghi đè save của Alien Pet hoặc Slime Trial. Export dùng thư mục
  `Builds/SpatialLab/iOS`, vì vậy không dùng `--native-only` khi đổi giữa hai catalog/bundle.
- Chơi trong Editor: mở `Assets/_Game/Venom/SlimeTrial/COgheSlimeS1.unity` (S2, S3 tương tự), bấm Play. Chuột: nhấn-kéo-thả.
  Phím: `R` thử lại, `P` dừng, `1`/`2`/`3` đổi màn. Mac build chưa làm.
- Sinh lại scene (đã commit sẵn, chỉ cần khi sửa builder):
  `Unity -batchmode -nographics -projectPath "/Volumes/Phone SSD/GravityBox-slime" -executeMethod GravityBox.Editor.VenomCampaignBuilder.GenerateSlimeTrial -quit`
  Lưu ý: bước art của builder ghi thêm keyword `_EMISSION` vào `Art/DayLab/Quiet mint light.mat` (vật liệu dùng chung); revert file đó sau khi sinh.
- Test (không gồm Explicit):
  `Unity -batchmode -projectPath "/Volumes/Phone SSD/GravityBox-slime" -runTests -testPlatform PlayMode -testFilter "GravityBox.Tests.COgheSlimeTrialTests"`
- Tìm cú bật (Explicit): `…COgheSlimeTrialTests.SlimeSearchS1` / `S2` / `S3` → `Artifacts/SlimeTrial/search-*.txt`.
- Quay clip (Explicit): `…SlimeClipS1` / `S2` / `S3` → `Artifacts/SlimeTrial/clips/*/f####.png` + `captions.tsv`;
  encode bằng `~/.buzz/.scratch/slime-trial/build_clip.py` (Pillow + ffmpeg, rồi remux bỏ metadata).

## File

| Loại | Đường dẫn |
| --- | --- |
| Điều khiển, HUD, phản hồi kéo | `Assets/_Game/Venom/Runtime/Slime/COgheSlimeControl.cs` |
| Cơ quan | `Runtime/Slime/COgheSlimePad.cs` (thùng trên ray đè nút), `COgheSlimeLaser.cs`, `COgheSlimeFan.cs` (gió theo vùng, cửa chớp) |
| Móc vào runtime chung | `VenomCampaign.cs` (chuyển pointer cho slime, bỏ ghi save khi thắng, giữ khung camera), `VenomCampaignInput.cs` (huỷ kéo khi reset/touch), `VenomCampaignMotion.cs` (`Detach`), `VenomCampaignCamera.cs` (khung phòng). Các nhánh chỉ chạy khi scene có `COgheSlimeControl`. |
| Builder | `Assets/_Game/Editor/COgheSlimeTrialLevels.cs`; `COgheGlassPreviewBuilder.SpatialArtKey` thêm nhánh `Slime…` (trước đó lần sinh đầu đã ghi đè mesh kính Spatial Level01–03; đã revert, không commit). |
| Scene / definition / mesh | `Assets/_Game/Venom/SlimeTrial/`, `Art/DayLab/Meshes/SlimeTrial/`, `Art/DayLab/Meshes/SpatialGlass/SlimeS1–S3/`; 3 scene thêm cuối `EditorBuildSettings`. |
| Test | `Assets/_Game/Tests/PlayMode/COgheSlimeTrialTests.cs` (harness), `…ProofTests.cs`, `…Search.cs`, `…Clips.cs` |
| Bằng chứng | `Artifacts/SlimeTrial/` (không commit: search, solves, wander, layout, clips) và các file trong thư mục này |

## Kiểm chứng cuối (19/11/2026, Mac M-series, Unity 6000.3.19f1 batch)

| Bộ | Commit | Kết quả |
| --- | --- | --- |
| EditMode đầy đủ | `a1ebb64e` | 18/18 đạt |
| PlayMode đầy đủ (cả repo) | `a1ebb64e` | 1097 ca: 1030 đạt, 1 lỗi, 66 bỏ qua (Explicit), 64,5 phút |
| Lỗi duy nhất: `COgheProductUITests.FlowerCrownKeepsItsOwnColourPalette` | — | môi trường: test ghi PNG vào `Artifacts/COghePlaytestRefinement/` mà không tạo thư mục (file test không đổi so với `b8b69f03`, không có `CreateDirectory`); tạo thư mục rồi chạy lại ở `8e5522bc`: đạt |
| 30 test Slime Trial (không Explicit) sau review Codex | `8e5522bc` | 30/30 đạt (solve 60/30 fps từ load mới và sau THỬ LẠI cho S1, S2, S3 A, S3 B; huỷ; huỷ giữa thả và tick; lỗ thoát vs xuyên kính; retry khôi phục; S3 cần một trong hai đường; layout 720×1280/720×1612; chuột + touch thật; wander 3×40 cú) |

Review độc lập của Codex (`~/.buzz/WORK_LOGS/SLIME_TRIAL_REVIEW_2026_11_19.md`): 2 lỗi P2 + 1 gate, đã sửa ở `8e5522bc`.

## S4–S8: năm phòng lớn hơn, camera đi theo (27/11/2026)

Yêu cầu: Mrk 26/11/2026 04:07 UTC (thread Buzz `0a0d672f…`): "Với style này mày thiết kế thêm 5 màn chơi, thể hiện nhiều hơn
tính chất và đặc tính slime của COghe. Có thể mở rộng cái hộp (…) chiều dọc hoặc ngang, Camera di chuyển khi COghe di chuyển".
Nhánh `claude/slime-s4-s8` (local, không push), từ `5490af41`. Kế hoạch: `~/.buzz/PLANS/SLIME_TRIAL_S4_S8_PLAN.md`.
Cùng luật S1–S3: một thao tác (kéo lùi–thả), hộp kính nhìn ngang, làn z = 0, kính trần bám, lớp phủ tím trơn; ngoài
`SpatialOrder`, không save, không DNA (`ProgressKey = coghe.slime.trial`). Trạng thái: **Prototype, Editor/batch Mac, chưa ai cầm máy chơi.**

| Phòng | Hộp (cm) | Tính chất | Hồ sơ |
| --- | --- | --- | --- |
| S4 Giếng kính | 60 × 180 | Bám: nhảy giữa các mảng kính trần, dải tím trượt | [S4](S4.md) |
| S5 Hành lang khe | 200 × 60 | Dẹp: khe 3,5 cm, thân 6,8 cm | [S5](S5.md) |
| S6 Phòng nảy | 120 × 120 | Đàn hồi: dải xanh nảy, không bám | [S6](S6.md) |
| S7 Tháp quạt | 60 × 210 | Nhẹ: cột gió nâng thân đang bay, thùng bật quạt | [S7](S7.md) |
| S8 Phòng máy | 160 × 140 | Tổng hợp, hai đường (bám + nảy / thùng + laser + khe) | [S8](S8.md) |

### Phần dùng chung

| Mục | Giá trị |
| --- | --- |
| Cỡ phòng | Theo từng màn (`SlimeLevel.Min/Max` trong builder → `COgheSlimeControl.RoomMin/RoomMax`). S1–S3 giữ 60 × 80 × 20; file scene S1–S3 không đổi byte nào. |
| Camera đi theo (`COgheSlimeControl.Follow`, `VenomCampaignCamera.Frame`) | Khung = phòng S1–S3 (60 × 80 × 20 cm + lề), nên slime to bằng S1 (test so `orthographicSize`). Đích = tâm thân + nhìn trước theo vận tốc 0,22 s (tối đa 14 cm), kẹp để khung chơi không ra ngoài phòng (phòng thấp hơn khung thì căn giữa trục đó), lerp 10/s như cũ, nhảy (snap) khi load/THỬ LẠI, đứng yên khi đang kéo. Chỉ trình bày, không chạm trạng thái mô phỏng. |
| Mũi tên "LỐI RA" | Lỗ thoát ngoài khung → mũi tên mint ở mép khung chỉ về lỗ. |
| Chọn màn | 8 màn: nút ◀ (màn) ▶, ba nút 40u trong đúng dải 128u cũ, quay vòng; THỬ LẠI, DỪNG, vùng chơi không đổi. Phím 1–8 vẫn nạp thẳng. |
| Mới ở runtime | `COgheSlimeBounce` (dải nảy: mặt trơn + PhysicsMaterial bounciness 0,9, combine Maximum, ma sát 0; đếm `Bounces`), `COgheSlimeFan.RunsWhenLoaded` (nút bật quạt), `Zone.Centring` (cột gió giữ thân khỏi trôi ngang; 0 ở S3). |
| Probe (Explicit, `COgheSlimeTrialProbes.cs`) | Khe: thân chui khe 3,5 cm ở mọi lực 10–100 % (dẹp còn 3,3 cm), không dội ngược. Nảy: bounciness 0,9 → thân nảy lại ≈ 0,64–0,68; 0,6 → ≈ 0,43–0,46. |
| Giới hạn năng lượng | Cú mạnh nhất (3,4 m/s) nâng tâm tối đa 0,59 m; ở khoảng ngang d: ≈ 0,59 − 0,42·d². Nảy không thêm năng lượng. Mọi ngưỡng "không đi tắt" dựa trên số này và được search kiểm. |

### Kiểm chứng S4–S8 (Mac M-series, Unity 6000.3.19f1 batch; suite đầy đủ ở `4bf7c3e0`, sửa test cuối `9fff6795`)

| Bộ | Commit | Kết quả |
| --- | --- | --- |
| EditMode đầy đủ | `4bf7c3e0` | 18/18 đạt |
| PlayMode đầy đủ (cả repo, gồm 71 test Slime Trial không Explicit) | `4bf7c3e0` | 1161 ca: 1081 đạt, 79 bỏ qua (Explicit), **1 lỗi**: `SlimeS7NeedsTheWind` (giả định sai trong test: một cú ném rơi lại bệ 1, đẩy thùng 1 lên nút, quạt B chạy; đúng luật chơi). 84,6 phút. Thư mục `Artifacts/COghePlaytestRefinement` tạo trước: test hoa đạt. `SlimeWanderS2` đạt. |
| Sửa test S7 (đo độ cao khi quạt B còn tắt) + chạy lại 6 test S7 | `9fff6795` | 6/6 đạt (chuỗi 60/30 fps load + THỬ LẠI, không gió, wander S7). Log lặp lại đúng nguyên nhân: 100°/100 % cao nhất 0,947 m khi B tắt, rồi đẩy thùng khi đáp. Suite đầy đủ **không** chạy lại sau `9fff6795` (chỉ đổi file test S7). |
| APK Android S1–S8 | build từ bản sao không dấu cách tại `4bf7c3e0` | `~/.buzz/OUTBOX/SlimeTrial/COghe-SlimeTrial-4bf7c3e0.apk`, 47 799 802 byte, sha256 `9859cc0a462d6432e21231127750a47aff1e39e94089a2774c204bbe2e0829ad`. Chỉ smoke trên emulator (AVD riêng, swiftshader): S1 mở, ◀ quay vòng S1 → S8 → S7 … S4, 2 cú bật ở S4, DỪNG/TIẾP, THỬ LẠI; logcat của app 0 exception. Chưa ai cầm máy chơi. |
| Lô S4–S8 (solve 60/30 fps từ load + sau THỬ LẠI cho S4 A/B, S5, S6 nảy 1/2 lần, S7, S8 dưới/trên; S4 hụt trượt xuống; wander S4–S8; layout 720×1280/1612 cả 8 màn; camera; nút chọn màn bằng chuột/chạm/phím thật; 5 clip) | `1378fa33` | 45/48; 3 lỗi đã sửa ở `212ceed9`: clip S8, S5 sau THỬ LẠI 60 fps (cú cuối dội lại từ mép khe 3, đổi sang −5°/50 %), test "không gió" S7 (giả định sai: cú 80° rơi lên thùng 1) |
| Lại 7 ca đó + clip S5/S8 | `212ceed9` | 7/7 đạt |
| 42 test cũ + S4 (S1–S4) | `224942b6` | 42/42 đạt (`SlimeWanderS2` seed 22 lần này đạt; đỏ ở `5490af41`, luật không đổi: coi là lúc có lúc không) |
| Wander (cú ngẫu nhiên) | `1378fa33` | S4 40 cú / S5 40 / S6 40 (10 thắng) / S7 40 / S8 60: 0 kẹt, 0 hạt ra ngoài hộp, 0 NaN |
| Search chống đi tắt S8 | `ae7030a9`–`1378fa33` | sàn → L2 thẳng 0/60; L1 dọc tường hoặc lên sàn trên 0/55 |
| Người chơi thật, thiết bị thật | — | **chưa chạy** |

Clip (tự chạy lại bằng test, không phải người chơi; `~/.buzz/OUTBOX/SlimeTrial/clips5/`): `slime-S4-1378fa33`, `slime-S5-212ceed9`,
`slime-S6-1378fa33`, `slime-S7-1378fa33`, `slime-S8-212ceed9` (mp4, không metadata). Code S4/S6/S7 không đổi giữa `1378fa33` và `212ceed9`.
APK: xem post cuối trong thread (build từ bản sao không dấu cách tại `4bf7c3e0`; chỉ chạy smoke trên emulator).

### Điều khiển kéo ra ngoài vùng chơi — 30/11/2026

Theo yêu cầu người dùng, cú kéo đã bắt đầu hợp lệ không bị huỷ khi thả ngoài vùng chơi.
Chỉ kiểm tra vùng ở lúc bắt đầu; tiếp tục tính hướng/lực từ vị trí ngón tay và giữ giới hạn lực cũ.
Áp dụng chung S1–S8; không đổi điều khiển chạm của T1/T2/T3/T5.

Kiểm chứng Editor PlayMode: **5/5 đạt**, kết quả `Artifacts/Tests/slime-drag-outside.xml`.
Hai test mới kiểm tra ra ngoài bốn cạnh, quay vào, thả trên Pause/Retry/đổi màn
ở S1 và S4, cùng chuỗi touch Input System thật qua ba nút HUD. Các test hồi quy
kiểm tra chuột/touch, kéo ngắn, lực tối đa, đang bay, pause/focus/retry và huỷ trước physics tick.
Đã build Release iOS, cài đè và mở Slime Compare trên iPhone 13 Pro Max ngày 30/11/2026; xác nhận tiến trình đang chạy. Log tại `Artifacts/SlimeTrial/iOS-DragOutside-20261130/`. Chưa kiểm chứng cảm giác kéo bằng tay trên thiết bị; bản này dành cho người dùng test.
