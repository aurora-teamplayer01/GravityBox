# COghe · C20 · High Tide

**Mẫu 3 · Pet Life · C20** · `coghe.pet.c20` · `COgheSlimeS120.unity` · `Room20.asset` · lưu bài `1/19`. Codex, 21/12/2026, bản thử macOS. [Hồ sơ chung và phép thử](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P19 và P20 cách nhau 434 mm theo chiều ngang. Có dòng ngược từ P6 tới P7. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Khiên đỡ từng cú cắn của cá sọc. Hết hơi hoặc bị cắn khi hết khiên thì chờ Retry và giữ vé. Mốc khí chỉ khôi phục khi mở lại một lượt còn sống.

Mở van đáy, cân hai phao, đi qua bể ngược dòng và kiện hàng, leo ngược về van cao. Cưỡi phao nổi theo thủy triều để bật qua cửa mái. Van 22 cấp nước tới dưới bệ chờ. Chốt 23 cho nước nâng phao tới sát mặt thoáng. Đừng bật lên mái trước khi phao tới nơi.

Đã vượt C19, đạt E3 và 50 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Khôi phục mốc khí 1, 2, 3, 4, 5, 6, 8, 9, 10, 12, 23 trong vé hiện tại. Thử lại đặt lại mạch.

Phòng rộng **5300 × 2720 mm**. Độ sâu ban đầu 429 mm. Tọa độ (x, y) tính từ đáy trái như trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (109, 565), cửa mái (4990, 2720). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 458, 0 | Đáy · khí | Mặt nước lên 502 |
| 2 | 843, 132 | Bệ trên ray 1 · khí | Ray 1 lên 383 |
| 3 | 1207, 196 | Bệ trên ray 2 · khí | Ray 2 lên 319 |
| 4 | 1566, 560 | Bệ trên ray 3 · khí | Ray 3 sang phải 558 |
| 5 | 2502, 124 | Bệ · khí | Đổi chốt |
| 6 | 2909, 122 | Bệ · khí | Đổi chốt |
| 7 | 3291, 0 | Đáy | Đổi chốt |
| 8 | 3631, 189 | Bệ · khí | Đổi chốt |
| 9 | 3985, 302 | Bệ trên ray 4 · khí | Ray 4 sang phải 437 |
| 10 | 4792, 166 | Bệ · khí | Đổi chốt |
| 11 | 5300, 269 | Vách phải | Đổi chốt |
| 12 | 4897, 474 | Bệ trên ray 5 · khí | Ray 5 lên 283 |
| 13 | 5300, 1030 | Vách phải · hẹn giờ | Đổi chốt |
| 14 | 4891, 1238 | Bệ | Đổi chốt |
| 15 | 4481, 974 | Bệ | Đổi chốt |
| 16 | 4066, 737 | Bệ | Đổi chốt |
| 17 | 3646, 978 | Bệ trên ray 6 | Ray 6 lên 342 |
| 18 | 3221, 1554 | Bệ | Đổi chốt |
| 19 | 3651, 1787 | Bệ | Đổi chốt |
| 20 | 4085, 1987 | Bệ trên ray 7 | Ray 7 sang phải 431 |
| 21 | 5300, 1778 | Vách phải · hẹn giờ | Đổi chốt |
| 22 | 4870, 1519 | Bệ | Mặt nước lên 1560, ray 7 lùi trái 431 trong 1,08 giây để dọn đường cho phao |
| 23 | 4613, 1711 | Bệ trên ray 8 · khí | Ray 8 lên 554 · Mặt nước lên 2250 |
| 24 | 4933, 2415 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Khi thử lại, phao từng ép COghe vào gầm bệ ngang nếu đáp lệch trái. Chốt 22 nay thu bệ về x = 4085 trước khi cho bật tiếp. Tâm ray 7 cách tâm phao 528 mm. Bài thử kiểm tra khe hở sau chốt 22, mặt nước ở chốt 23 và đường qua 24 chốt. Đã qua cửa bằng 26 cú ở cả 30 và 60 Hz, thử khôi phục ở chốt 4 và thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Boss Thủy triều** · `coghe.pet.c20` · Pet Life / Flood Lab · C19 → C20 → ôn C01–C20. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Mốc ngập cuối gắn với lúc lên bè sau van. Mỗi chốt là một trạm hồi được lưu theo vé đang chơi.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Kết chương bằng ba pha. Dâng nước để cân hai phao, đi toa đến van cao rồi dùng bè đưa cả cơ thể lên cửa mái. Toàn bộ thao tác đã học ở C11–C19.

Cần qua C19, đạt E3 và tổng 50 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−546, −255), O là lỗ mái (346, 500) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy. Dấu ~ chỉ mặt nước ban đầu.

```text
──────────────────────────────────────O────────────
│                                                 │
│                                                 │
│                                                 │
│                                                 │
│                                             5   │
│                                                 │
│                          4                      │
│                                                 │
│                                                 │
│~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~│
│    2           3                    6           │
│                                                 │
│   S                                             │
────────────1──────────────────────────────────────
```

Đơn vị mm, x sang phải từ −655 tới 655, y hướng lên từ −300 tới 500. Mặt nước từ y = −91 lên 10 rồi 290. Hai phao rộng 168, toa 167. Bè cuối rộng 187 nằm thẳng dưới lỗ mái x = 346.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Van (−329, −300) | Bật xuống phải tới van đáy. | Nước dâng tới y = 10. Nếu trượt, lấy đà từ đáy. |
| 2. Phao (−517, −102) | Đáp phao trái. | Phao lên 124 trong 0,88 s và khóa tại y = 22. |
| 3. Phao (−213, −156) | Đổi sang phao bên phải. | Phao lên 178 trong 0,88 s, hai mặt phao ngang nhau. |
| 4. Toa (50, 73) | Từ cặp phao bật lên toa. | Toa đi 203 sang phải trong 0,88 s đến x = 253. |
| 5. Van (548, 222) | Đáp lên van cao bên phải. | Toa lùi 203 tới x = 50 trong 0,88 s, nhường đường cho bè. |
| 6. Bè (346, −151) | Bật xuống bè rồi chờ hành trình kết thúc. | Nước dâng đến y = 290. Bè lên 452 trong 1,76 s tới y = 301. Hai cánh trên mái mở. |
| O | Bật qua lỗ mái sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử lấy đà từ vách khi sang van cao. Từ cặp phao không thể bỏ qua toa hoặc bật ra mái sớm.

Khi cạn hơi, COghe trở về điểm đầu hoặc trạm đã chốt gần nhất sau khi bệ dừng. Các điểm hồi lần lượt là van đáy → phao trái → phao phải → toa → van trên → bè cuối. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) điều khiển 4 bệ động theo hành trình ở mục 4. Chờ bệ dừng trước khi tính chốt mới hoặc mở cửa. Sức bền cho 5–7 giây dưới nước. Trồi lên hoặc vào túi khí sẽ hồi đầy.

Khi tải lại vé, [AirStop](../../../../../Studies/PetLife/Assets/TankChamber.cs) phục hồi chốt và vị trí bệ ở trạm khí đã lưu. Mốc của phòng này là 1–6 (cả sáu trạm). Retry chủ động đặt lại trạm.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Bọt và thanh khí](../../../../../Studies/PetLife/Assets/World/TankArt.cs) báo độ ngập, thanh khí chuyển vàng dưới 25%. Kiểm tra mức gợi ý ở Boss và cảnh mở hai cánh cửa mái. Thắng có âm thanh và bảng XP. [Ảnh C20 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C20.png).

## 7. Độ khó và ngân sách runtime

6 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **9 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Toa cắt đường nâng cuối, rơi lúc nước dâng hoặc còn hạt ở mép cửa mái. Đo chi phí tiếp xúc của 32 hạt, bệ động, nước và bọt cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=20` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt. Đã kiểm tra tải lại lượt ở chốt 4/6. Toa trở về vị trí sau chặng đi, van trên là mục tiêu tiếp theo.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C19 → C20 → ôn C01–C20. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS120.unity` cùng `Room20.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 20, chỉ số trong game 19. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Sau Boss, vòng ôn chạy qua cả 20 phòng. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
