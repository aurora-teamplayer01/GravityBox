# COghe · C12 · Switch Sides

**Mẫu 4 · Pet Life · C12** · `coghe.pet.c12` · `COgheSlimeS112.unity` · `Room12.asset` · lưu bài `1/11`. Codex, 21/12/2026, bản thử macOS. [Đối chiếu bản đảo hướng](../../../../Verification/COghePetLife/GlassRoutes/README.md) · [Bản 3](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P13 và P14 cách nhau 395 mm theo chiều ngang. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

Nâng cửa trái để miệng cửa cách nút 71 mm. [Đối chiếu trước và sau](../../../../Verification/COghePetLife/Clearance/README.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Ký sinh trùng bò trên kính. Chạm viên thuốc để hồi lực bật.

Bật lùi gọi dải bám hạ xuống, leo ở vách phải, vượt nhánh thấp rồi bật khỏi dải trái lên chốt cuối. Bệ đầu thay đổi vị trí sau chốt 1. Trượt dải thì bật lại từ chân vách.

Đã vượt C11, đạt E2 và 30 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Phòng khô, không có trạm khí. Thử lại đặt lại mạch.

Phòng rộng **3650 × 2160 mm**. Tọa độ (x, y) tính từ đáy trái sau khi áp dụng phép đổi x thành chiều rộng trừ x trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (3335, 45), cửa trái (0, 1540). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 3527, 0 | Đáy | Ray 1 xuống 480 |
| 2 | 3608, 364 | Vách phải trên ray 1 · hẹn giờ | Đổi chốt |
| 3 | 3195, 536 | Bệ | Đổi chốt |
| 4 | 3650, 793 | Vách phải · hẹn giờ | Đổi chốt |
| 5 | 3253, 1036 | Bệ | Đổi chốt |
| 6 | 2830, 788 | Bệ | Đổi chốt |
| 7 | 2448, 408 | Bệ | Đổi chốt |
| 8 | 2051, 0 | Đáy | Đổi chốt |
| 9 | 1670, 220 | Bệ | Đổi chốt |
| 10 | 1275, 481 | Bệ | Đổi chốt |
| 11 | 1650, 717 | Bệ | Đổi chốt |
| 12 | 1246, 967 | Bệ | Đổi chốt |
| 13 | 855, 733 | Bệ | Đổi chốt |
| 14 | 460, 998 | Bệ | Đổi chốt |
| 15 | 0, 1286 | Vách trái · hẹn giờ | Đổi chốt |
| 16 | 470, 1336 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Đường qua 16 chốt và cửa cần 17 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Đổi tay** · `coghe.pet.c12` · Pet Life / Flood Lab · C11 → C12 → C13. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Dải phải hạ một lần rồi đứng yên. Sức mạnh tăng thời gian căn cú bật, chưa có chuyến bệ tuần hoàn.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Gọi dải từ xa rồi đổi vách trước khi hết thời gian bám. Sau hai dải, bệ giữa cho phép nghỉ để chuẩn bị dùng đối trọng ở C13.

Cần qua C11, đạt E2 và tổng 30 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−65, −255), O là lỗ phải (385, 210) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                                                 │
3                                                 O
│                                                 │
│                                                 │
│                                              2  │
│                       4                         │
│                                                 │
│                                                 │
│                                                 │
│                    S                            │
─────────1─────────────────────────────────────────
```

Đơn vị mm, x sang phải từ −385 tới 385, y hướng lên từ −300 tới 500. Dải phải trên trụ 38 × 199. Bệ giữa rộng 188, mặt trên ở y = −5. Vách trái có dải dài 255.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Đĩa (−250, −300) | Bật xuống trái để hạ trụ. | Trụ phải tụt 257 trong 0,88 s. Chờ dải dừng. |
| 2. Dải phải (346, 45) | Bật lên mặt trái của trụ đã hạ. | Vạch đếm bắt đầu. Rơi thì bật lại từ sàn. |
| 3. Dải trái (−385, 195) | Đổi sang vách trái. | Đèn chuyển về giữa. Không cần tiếp tục giữ dải. |
| 4. Chốt (−18, −5) | Đáp từ trên xuống bệ giữa. | Đèn chốt chuyển màu, cửa phải mở. |
| O | Bật qua lỗ phải sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử nghỉ trên gờ giữa khi đổi vách. Gờ chỉ tính điểm sau dải trái.

Rơi hụt thì dùng sàn hoặc gờ để ngắm lại, chốt đã sáng vẫn giữ. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) điều khiển 1 bệ động theo hành trình ở mục 4. Chờ bệ dừng trước khi tính chốt mới hoặc mở cửa. Dải ba vạch nhả sau 2,8–4,2 giây tùy Sức mạnh.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Cơ quan](../../../../../Studies/PetLife/Assets/World/TankArt.cs) vẽ theo vị trí vật lý. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C12 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C12.png).

## 7. Độ khó và ngân sách runtime

4 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **6 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Hạt kẹt giữa trụ và vách phải khi trụ hạ, đổi dải sát hạn. Đo chi phí tiếp xúc của 32 hạt, bệ động, kính và tín hiệu cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=12` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C11 → C12 → C13. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS112.unity` cùng `Room12.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 12, chỉ số trong game 11. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Kiểm tra đường tới C13 qua bản đồ. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
