# COghe · C13 · Crane Lift

**Mẫu 3 · Pet Life · C13** · `coghe.pet.c13` · `COgheSlimeS113.unity` · `Room13.asset` · lưu bài `1/12`. Codex, 21/12/2026, bản thử macOS. [Hồ sơ chung và phép thử](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P16 và P17 cách nhau 400 mm theo chiều ngang. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Ký sinh trùng bò trên kính. Chạm viên thuốc để hồi lực bật.

Nhấn đối trọng cho thang bên kia nhô lên, đi vòng qua bậc cao rồi đổi sang hai thang độc lập. Chờ thang nâng xong mới đổi hướng. Hai ròng rọc đầu đi ngược nhau.

Đã vượt C12, đạt E2 và 30 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Phòng khô, không có trạm khí. Thử lại đặt lại mạch.

Phòng rộng **3950 × 2090 mm**. Tọa độ (x, y) tính từ đáy trái như trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (109, 45), cửa phải (3950, 1560). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 401, 208 | Bệ trên ray 1 | Ray 1 xuống 110 · Ray 2 lên 202 |
| 2 | 779, 330 | Bệ trên ray 2 | Đổi chốt |
| 3 | 410, 604 | Bệ | Đổi chốt |
| 4 | 0, 866 | Vách trái · hẹn giờ | Đổi chốt |
| 5 | 409, 1090 | Bệ | Đổi chốt |
| 6 | 823, 875 | Bệ | Đổi chốt |
| 7 | 1196, 505 | Bệ | Đổi chốt |
| 8 | 1600, 0 | Đáy | Đổi chốt |
| 9 | 1966, 204 | Bệ trên ray 3 | Ray 3 lên 370 |
| 10 | 2370, 800 | Bệ | Đổi chốt |
| 11 | 2744, 512 | Bệ | Đổi chốt |
| 12 | 3112, 268 | Bệ | Đổi chốt |
| 13 | 3475, 483 | Bệ trên ray 4 | Ray 4 lên 261 |
| 14 | 3950, 945 | Vách phải · hẹn giờ | Đổi chốt |
| 15 | 3499, 1130 | Bệ | Đổi chốt |
| 16 | 3104, 1370 | Bệ | Đổi chốt |
| 17 | 3504, 1607 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Đường qua 17 chốt và cửa cần 18 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Cần trục** · `coghe.pet.c13` · Pet Life / Flood Lab · C12 → C13 → C14. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Hai bệ chạy ngược chiều từ lần đáp đầu. Hành trình cố định theo ray, dây minh họa quan hệ giữa hai bệ, chưa mô phỏng lực căng.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Nhận ra cặp bệ nối qua ròng rọc. Quan sát chiều dịch chuyển rồi chọn lúc đổi bệ, chuẩn bị cho toa chạy ngang ở C14.

Cần qua C12, đạt E2 và tổng 30 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−321, −255), O là lỗ phải (430, 210) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                                                 │
│                                                 O
│                                                 │
│                                          3      │
│                                                 │
│                              2                  │
│                 1                               │
│                                                 │
│                                                 │
│     S                                           │
───────────────────────────────────────────────────
```

Đơn vị mm, x sang phải từ −430 tới 430, y hướng lên từ −300 tới 500. Đối trọng trái rộng 178, bệ nâng phải 159, gờ công tắc 158. Hai bánh dẫn đặt phía trên cặp bệ.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Đối trọng (−120, −56) | Đáp lên đối trọng bên trái. | Đối trọng xuống 135 tới y = −191. Bệ phải cùng lúc lên 135 từ y = −175 tới −40 trong 0,88 s. |
| 2. Bệ nâng (111, −40) | Đổi sang bệ bên phải vừa nâng. | Chốt trên gờ cao sáng. Nếu trượt, dùng sàn lấy đà lại. |
| 3. Chốt (309, 81) | Từ bệ nâng bật lên gờ cao. | Chốt đổi màu và cửa phải mở. |
| O | Bật qua lỗ phải sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử đổi bệ bằng một cú hoặc dùng sàn làm điểm trung gian. Va vào mặt dưới không được tính.

Rơi hụt thì dùng sàn hoặc gờ để ngắm lại, chốt đã sáng vẫn giữ. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) điều khiển 2 bệ động theo hành trình ở mục 4. Chờ bệ dừng trước khi tính chốt mới hoặc mở cửa.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Cơ quan](../../../../../Studies/PetLife/Assets/World/TankArt.cs) vẽ theo vị trí vật lý. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C13 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C13.png).

## 7. Độ khó và ngân sách runtime

3 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **4 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Hạt bị kéo kẹt ở mép bệ nâng hoặc bỏ lại khi đổi bệ. Đo chi phí tiếp xúc của 32 hạt, bệ động, kính và tín hiệu cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=13` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C12 → C13 → C14. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS113.unity` cùng `Room13.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 13, chỉ số trong game 12. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Kiểm tra đường tới C14 qua bản đồ. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
