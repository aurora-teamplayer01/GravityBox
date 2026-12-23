# COghe · C14 · Rail Hop

**Mẫu 4 · Pet Life · C14** · `coghe.pet.c14` · `COgheSlimeS114.unity` · `Room14.asset` · lưu bài `1/13`. Codex, 21/12/2026, bản thử macOS. [Đối chiếu bản đảo hướng](../../../../Verification/COghePetLife/GlassRoutes/README.md) · [Bản 3](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P15 và P16 cách nhau 405 mm theo chiều ngang. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

Hạ cửa trái xuống dưới dải hẹn giờ. Hai mép cách nhau 77 mm. [Đối chiếu trước và sau](../../../../Verification/COghePetLife/Clearance/README.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Ký sinh trùng bò trên kính. Chạm viên thuốc để hồi lực bật.

Gọi toa ở vách phải, luồn dưới vách chắn rồi đổi sang thang đứng. Bật lên tay đòn để vượt trụ trước khi leo vách trái. Đoạn cao buộc quay đầu hai lần. Đừng lao thẳng tới lỗ khi chốt còn xám.

Đã vượt C13, đạt E2 và 30 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Phòng khô, không có trạm khí. Thử lại đặt lại mạch.

Phòng rộng **4110 × 2330 mm**. Tọa độ (x, y) tính từ đáy trái sau khi áp dụng phép đổi x thành chiều rộng trừ x trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (4001, 45), cửa trái (0, 1430). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 3658, 0 | Đáy | Ray 1 sang phải 109 |
| 2 | 4110, 322 | Vách phải · hẹn giờ | Đổi chốt |
| 3 | 3404, 189 | Bệ trên ray 1 | Ray 1 sang trái 581 |
| 4 | 2466, 406 | Bệ trên ray 2 | Ray 2 lên 261 |
| 5 | 2836, 889 | Bệ | Đổi chốt |
| 6 | 2470, 1132 | Bệ | Đổi chốt |
| 7 | 2069, 868 | Bệ | Đổi chốt |
| 8 | 1709, 498 | Bệ | Đổi chốt |
| 9 | 1324, 0 | Đáy | Đổi chốt |
| 10 | 1090, 228 | Bệ treo | Quay nửa vòng qua trụ đến (670, 326) trong 2,15 giây |
| 11 | 390, 592 | Bệ | Đổi chốt |
| 12 | 0, 879 | Vách trái · hẹn giờ | Đổi chốt |
| 13 | 440, 1042 | Bệ | Đổi chốt |
| 14 | 835, 1286 | Bệ | Đổi chốt |
| 15 | 1235, 1530 | Bệ | Đổi chốt |
| 16 | 830, 1770 | Bệ | Đổi chốt |
| 17 | 0, 1690 | Vách trái · hẹn giờ | Đổi chốt |
| 18 | 457, 1540 | Bệ | Mở cửa |

**Cơ quan mới.** Trụ ở x = 890 mm cao 256 mm, rộng 90 mm. Bệ luôn nằm ngang. Tâm bệ đi trên cung tròn bán kính 216 mm quanh trục (880, 256). Nếu nội suy thẳng từ điểm đón đến điểm trả, bệ sẽ xuyên qua trụ. Chạm bệ để khởi động, tiếp tục kéo thả như cũ khi sang phía đối diện.

**Nghiệm thu trên Mac.** Đường qua 18 chốt và cửa cần 19 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Vượt toa** · `coghe.pet.c14` · Pet Life / Flood Lab · C13 → C14 → C15. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Toa B nâng thẳng đứng. Các chốt đều bắt buộc, chưa có đường tắt bỏ toa.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Dùng toa ngang để qua dưới vách, rồi chuyển sang toa đứng. Hai bậc cuối buộc người chơi đổi hướng trước khi thử đảo ray ở C15.

Cần qua C13, đạt E2 và tổng 30 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−531, −255), O là lỗ phải (640, 210) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy.

```text
───────────────────────────────────────────────────
│                   ┃                             │
│                   ┃                             │
│                   ┃                             │
│                   ┃            6                │
│                   ┃                             O
│                   ┃                        5    │
│                   ┃                             │
│                   ┃                             │
2                                                 │
│                                 4               │
│              3                                  │
│                                                 │
│   S                                             │
───────────1───────────────────────────────────────
```

Đơn vị mm, x sang phải từ −640 tới 640, y hướng lên từ −300 tới 500. Vách treo tại x = −124, rộng 67, đáy y = 68. Khoảng từ trần hầm tới mặt toa A là 197. Hai bậc rộng 186 và 170.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Đĩa (−348, −300) | Gọi toa từ sàn trái. | Toa A từ x = −105 đi 153 sang trái trong 0,88 s. |
| 2. Dải (−640, 14) | Bật lên vách trái có ba vạch. | Chốt trên toa A sáng. Trượt thì lấy đà từ sàn. |
| 3. Toa A (−258, −129) | Đáp lên toa và ở lại khi qua vách. | Toa đi 275 sang phải trong 1,18 s tới x = 17. |
| 4. Toa B (235, −83) | Đổi toa sau khi ra khỏi hầm. | Toa B nâng 100 trong 0,88 s tới y = 17. |
| 5. Bậc (502, 132) | Bật sang phải lên bậc thấp. | Bậc trái phía trên sáng. Hụt thì dùng lại toa B. |
| 6. Bậc (214, 284) | Bật ngược lên bậc cao. | Cửa phải mở. Đổi hướng lần cuối để thoát. |
| O | Bật qua lỗ phải sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử lấy đà trên kính sau khi đã chốt toa A. Bật mạnh tới bậc cuối trước bậc thấp không được mở cửa.

Rơi hụt thì dùng sàn hoặc gờ để ngắm lại, chốt đã sáng vẫn giữ. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) điều khiển 2 bệ động theo hành trình ở mục 4. Chờ bệ dừng trước khi tính chốt mới hoặc mở cửa. Dải ba vạch nhả sau 2,8–4,2 giây tùy Sức mạnh.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Cơ quan](../../../../../Studies/PetLife/Assets/World/TankArt.cs) vẽ theo vị trí vật lý. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C14 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C14.png).

## 7. Độ khó và ngân sách runtime

6 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **7 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Vách treo quệt đỉnh đầu khi toa qua hầm, camera theo kịp cú đổi bậc. Đo chi phí tiếp xúc của 32 hạt, bệ động, kính và tín hiệu cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=14` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C13 → C14 → C15. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS114.unity` cùng `Room14.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 14, chỉ số trong game 13. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Kiểm tra đường tới C15 qua bản đồ. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
