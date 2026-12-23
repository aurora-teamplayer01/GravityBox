# COghe · C15 · Reverse Rail

**Mẫu 3 · Pet Life · C15** · `coghe.pet.c15` · `COgheSlimeS115.unity` · `Room15.asset` · lưu bài `1/14`. Codex, 21/12/2026, bản thử macOS. [Hồ sơ chung và phép thử](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P16 và P17 cách nhau 410 mm theo chiều ngang. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Ký sinh trùng bò trên kính. Chạm viên thuốc để hồi lực bật.

Nhấn đối trọng, kích đảo chiều trên cao, đón lại chính toa đó rồi nối chuyến qua thang, bè thấp và bè cao. Nhìn chốt vàng khi xe trở về. Hãy đợi toa đổi chiều, tránh rơi khỏi ray khi bật quá sớm.

Đã vượt C14, đạt E2 và 30 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Phòng khô, không có trạm khí. Thử lại đặt lại mạch.

Phòng rộng **4010 × 2460 mm**. Tọa độ (x, y) tính từ đáy trái như trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (109, 45), cửa phải (4010, 1870). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 420, 181 | Bệ trên ray 1 | Ray 1 xuống 115 |
| 2 | 800, 210 | Bệ trên ray 2 | Ray 2 sang phải 377 |
| 3 | 790, 505 | Bệ | Ray 2 sang trái 794 |
| 4 | 383, 210 | Bệ trên ray 2 | Ray 2 sang phải 921 |
| 5 | 1668, 446 | Bệ trên ray 3 | Ray 3 lên 416 |
| 6 | 1274, 1096 | Bệ | Đổi chốt |
| 7 | 1689, 1360 | Bệ | Đổi chốt |
| 8 | 2083, 1047 | Bệ | Đổi chốt |
| 9 | 2469, 686 | Bệ | Đổi chốt |
| 10 | 2832, 352 | Bệ | Đổi chốt |
| 11 | 3176, 155 | Bệ trên ray 4 | Ray 4 sang phải 387 |
| 12 | 4010, 436 | Vách phải · hẹn giờ | Đổi chốt |
| 13 | 3612, 694 | Bệ | Đổi chốt |
| 14 | 3232, 946 | Bệ | Đổi chốt |
| 15 | 2832, 1193 | Bệ | Đổi chốt |
| 16 | 2427, 1458 | Bệ | Đổi chốt |
| 17 | 2837, 1654 | Bệ trên ray 5 | Ray 5 sang phải 678 |
| 18 | 4010, 1610 | Vách phải · hẹn giờ | Đổi chốt |
| 19 | 3590, 1915 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Đường qua 19 chốt và cửa cần 20 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Đảo chiều** · `coghe.pet.c15` · Pet Life / Flood Lab · C14 → C15 → C16. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Mỗi chặng chỉ chạy sau lần đáp hợp lệ. Cửa bên phải ở y = −86, thấp hơn các phòng trước.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Nhận ra mình cần trở lại cùng một toa sau khi bấm chốt trên cao. Cửa hạ thấp giúp đọc hướng về trước khi C16 đưa thêm nước.

Cần qua C14, đạt E2 và tổng 30 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−371, −255), O là lỗ phải thấp (480, −86) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                                                 │
│                                                 │
│                3                                │
│                                                 │
│                                                 │
│                                                 │
│                1                                O
│                           4 2                   │
│                                                 │
│     S                                           │
───────────────────────────────────────────────────
```

Đơn vị mm, x sang phải từ −480 tới 480, y hướng lên từ −300 tới 500. Đối trọng rộng 191. Toa rộng 184, chạy trên y = −122. Chốt đảo hướng trên gờ rộng 181 nằm về bên trái đường ray.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Đối trọng (−151, −49) | Đáp lên bệ trái. | Bệ hạ 113 tới y = −162 trong 0,88 s, mở lượt toa đầu. |
| 2. Toa (101, −122) | Bật qua toa. | Toa sang phải 203 trong 1,25 s tới x = 304. |
| 3. Chốt (−153, 161) | Bật ngược lên gờ trái. | Toa quay về x = 56 trong 0,88 s. Chốt giữ nguyên khi rơi. |
| 4. Toa (56, −122) | Đáp lên cùng toa sau khi đảo ray. | Toa sang phải 267 tới x = 323 trong 1,25 s, dừng rồi mở cửa. |
| O | Bật qua lỗ phải thấp sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử dùng gờ hoặc kính làm điểm lấy đà khi quay về chốt. Không tính hai lần đáp liên tiếp trước khi đảo hướng.

Rơi hụt thì dùng sàn hoặc gờ để ngắm lại, chốt đã sáng vẫn giữ. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) điều khiển 2 bệ động theo hành trình ở mục 4. Chờ bệ dừng trước khi tính chốt mới hoặc mở cửa.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Cơ quan](../../../../../Studies/PetLife/Assets/World/TankArt.cs) vẽ theo vị trí vật lý. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C15 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C15.png).

## 7. Độ khó và ngân sách runtime

4 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **5 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Rời toa sớm hoặc mất điểm ngắm lúc toa chạy chặng cuối. Đo chi phí tiếp xúc của 32 hạt, bệ động, kính và tín hiệu cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=15` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C14 → C15 → C16. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS115.unity` cùng `Room15.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 15, chỉ số trong game 14. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. C16 cần E3 với 50 điểm. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
