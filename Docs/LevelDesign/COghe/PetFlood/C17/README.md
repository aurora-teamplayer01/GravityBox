# COghe · C17 · Deep Dive

**Mẫu 3 · Pet Life · C17** · `coghe.pet.c17` · `COgheSlimeS117.unity` · `Room17.asset` · lưu bài `1/16`. Codex, 21/12/2026, bản thử macOS. [Hồ sơ chung và phép thử](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P19 và P20 cách nhau 420 mm theo chiều ngang. Có dòng ngược từ P2 tới P3. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Khiên đỡ từng cú cắn của cá sọc. Hết hơi hoặc bị cắn khi hết khiên thì chờ Retry và giữ vé. Mốc khí chỉ khôi phục khi mở lại một lượt còn sống.

Lặn dưới vách, bật qua dòng ngược, mượn dòng xiên để ngoi lên rồi quay xuống bể thứ hai bám tường ướt. Chui qua đáy vách ở x 632, độ hở 260. Không kéo cao khi đang ở gầm. Mũi tên đổi chiều sau van thứ ba.

Đã vượt C16, đạt E3 và 50 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Khôi phục mốc khí 2, 4, 13 trong vé hiện tại. Thử lại đặt lại mạch.

Phòng rộng **4500 × 2390 mm**. Độ sâu ban đầu 395 mm. Tọa độ (x, y) tính từ đáy trái như trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (109, 445), cửa phải (4500, 1760). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 435, 0 | Đáy | Đổi chốt |
| 2 | 813, 121 | Bệ · khí | Đổi chốt |
| 3 | 1173, 0 | Đáy | Đổi chốt |
| 4 | 1550, 186 | Bệ · khí | Đổi chốt |
| 5 | 1884, 413 | Bệ | Đổi chốt |
| 6 | 2247, 588 | Bệ trên ray 1 | Ray 1 lên 352 |
| 7 | 1868, 1192 | Bệ | Đổi chốt |
| 8 | 2240, 1441 | Bệ | Đổi chốt |
| 9 | 2626, 1132 | Bệ | Đổi chốt |
| 10 | 2997, 787 | Bệ | Đổi chốt |
| 11 | 3360, 483 | Bệ | Đổi chốt |
| 12 | 3713, 0 | Đáy | Đổi chốt |
| 13 | 4073, 171 | Bệ · khí | Đổi chốt |
| 14 | 4500, 280 | Vách phải | Đổi chốt |
| 15 | 4093, 515 | Bệ | Đổi chốt |
| 16 | 4500, 778 | Vách phải · hẹn giờ | Đổi chốt |
| 17 | 4087, 1016 | Bệ | Đổi chốt |
| 18 | 3682, 1262 | Bệ | Đổi chốt |
| 19 | 3272, 1502 | Bệ | Đổi chốt |
| 20 | 3692, 1730 | Bệ trên ray 2 | Ray 2 sang phải 359 |
| 21 | 4291, 1514 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Đường qua 21 chốt và cửa cần 22 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Lặn vòng** · `coghe.pet.c17` · Pet Life / Flood Lab · C16 → C17 → C18. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Túi khí là chốt bắt buộc. Chưa có nhánh lặn sâu bỏ lượt nghỉ. Đích của xung là gờ cố định.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Đọc đường chữ U và dùng túi khí giữa lượt lặn. Dòng đẩy ngược buộc căn lại cú nhảy rồi chuẩn bị cho lần đổi phao ở C18.

Cần qua C16, đạt E3 và tổng 50 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−421, 85), O là lỗ phải (530, 210) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy. Dấu ~ chỉ mặt nước ban đầu.

```text
───────────────────────────────────────────────────
│                ┃                                │
│                ┃                                │
│                ┃                                │
│                ┃                                │
│                ┃                                O
│                ┃                                │
│    S           ┃                         4      │
│~~~~~~~~~~~~~~~~┃~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~│
│                ┃                                │
│                                                 │
│                                                 │
│          1               2                      │
│                                                 │
───────────────────────────────────────3───────────
```

Đơn vị mm, x sang phải từ −530 tới 530, y hướng lên từ −300 tới 500. Mặt nước y = 23. Bờ trái ở (−421, 40). Vách treo rộng 63 tại x = −161, mép dưới y = −21, hở 279 đến sàn.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Gờ (−291, −167) | Lặn xuống gờ trái rộng 133. | Đèn túi khí sáng. Nếu đụng vách, xuống thấp thêm. |
| 2. Túi khí (35, −179) | Bật ngang dưới vách vào túi khí. | Hồi hơi. Khi còn ngập và x từ 140 đến 330, dòng đẩy sang trái. |
| 3. Van (298, −300) | Bật xuống phải tới van đáy. | Dòng ngược ngừng. Xung bọt đẩy lên, hơi lệch trái. |
| 4. Gờ khô (386, 78) | Bám gờ phải sau xung. | Cửa phải mở. Hụt thì lấy đà từ kính bên phải. |
| O | Bật qua lỗ phải sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử đi sát đáy và đi sát mép vách. Cả hai cần chạm túi khí dù Sức bền cao.

Khi cạn hơi, COghe trở về điểm đầu hoặc trạm đã chốt gần nhất sau khi bệ dừng. Các điểm hồi lần lượt là bờ trái → túi khí dưới nước → gờ khô bên phải. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) xử lý tiếp xúc đặc biệt. Cửa mở khi đủ chốt. Sức bền cho 5–7 giây dưới nước. Trồi lên hoặc vào túi khí sẽ hồi đầy.

Khi tải lại vé, [AirStop](../../../../../Studies/PetLife/Assets/TankChamber.cs) phục hồi chốt và vị trí bệ ở trạm khí đã lưu. Mốc của phòng này là 2 và 4 (túi khí, gờ phải). Retry chủ động đặt lại trạm.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Bọt và thanh khí](../../../../../Studies/PetLife/Assets/World/TankArt.cs) báo độ ngập, thanh khí chuyển vàng dưới 25%. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C17 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C17.png).

## 7. Độ khó và ngân sách runtime

4 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **9 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Mắc dưới vách kính, đổi hướng khi ngược dòng, hoặc cạn hơi gần van. Đo chi phí tiếp xúc của 32 hạt, nước và bọt cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=17` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C16 → C17 → C18. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS117.unity` cùng `Room17.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 17, chỉ số trong game 16. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Kiểm tra đường tới C18 qua bản đồ. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
