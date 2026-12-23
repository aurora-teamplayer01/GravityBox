# COghe · C16 · Air Pocket

**Mẫu 4 · Pet Life · C16** · `coghe.pet.c16` · `COgheSlimeS116.unity` · `Room16.asset` · lưu bài `1/15`. Codex, 21/12/2026, bản thử macOS. [Đối chiếu bản đảo hướng](../../../../Verification/COghePetLife/GlassRoutes/README.md) · [Bản 3](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P19 và P20 cách nhau 415 mm theo chiều ngang. Có dòng ngược từ P5 tới P6. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Khiên đỡ từng cú cắn của cá sọc. Hết hơi hoặc bị cắn khi hết khiên thì chờ Retry và giữ vé. Mốc khí chỉ khôi phục khi mở lại một lượt còn sống.

Lặn mở dòng nâng, lấy hơi trên phao, vượt bậc khô rồi trở xuống bể thứ hai trước cú bật lên cột nước. Đặt lực đủ lớn khi rời đáy. Dùng vùng bọt nâng giữa x 3505–3825 để tới trạm khí, sau đó chọn cung thấp để lặn lại.

Đã vượt C15, đạt E3 và 50 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Khôi phục mốc khí 2, 5, 6, 16, 17 trong vé hiện tại. Thử lại đặt lại mạch.

Phòng rộng **4360 × 2220 mm**. Độ sâu ban đầu 342 mm. Tọa độ (x, y) tính từ đáy trái sau khi áp dụng phép đổi x thành chiều rộng trừ x trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (4251, 445), cửa trái (0, 1600). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 3901, 0 | Đáy | Đổi chốt |
| 2 | 3482, 156 | Bệ trên ray 1 · khí | Ray 1 lên 280 |
| 3 | 3129, 634 | Bệ | Đổi chốt |
| 4 | 2755, 0 | Đáy | Đổi chốt |
| 5 | 2371, 142 | Bệ · khí | Đổi chốt |
| 6 | 1991, 222 | Bệ · khí | Đổi chốt |
| 7 | 1615, 418 | Bệ trên ray 2 | Ray 2 lên 245 |
| 8 | 1995, 898 | Bệ | Đổi chốt |
| 9 | 1616, 1131 | Bệ | Đổi chốt |
| 10 | 1285, 1349 | Bệ trên ray 3 | Ray 3 sang trái 442 |
| 11 | 483, 1123 | Bệ | Đổi chốt |
| 12 | 0, 975 | Vách trái · hẹn giờ | Đổi chốt |
| 13 | 627, 595 | Bệ | Đổi chốt |
| 14 | 847, 398 | Bệ | Đổi chốt |
| 15 | 1197, 0 | Đáy | Đổi chốt |
| 16 | 813, 140 | Bệ · khí | Đổi chốt |
| 17 | 332, 228 | Bệ trên ray 4 · khí | Ray 4 lên 686 |
| 18 | 0, 1242 | Vách trái · hẹn giờ | Đổi chốt |
| 19 | 446, 1437 | Bệ | Đổi chốt |
| 20 | 861, 1635 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Đường qua 20 chốt và cửa cần 21 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Bọt thở** · `coghe.pet.c16` · Pet Life / Flood Lab · C15 → C16 → C17. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Xung bọt xuất hiện một lần. Bệ khí nâng theo ray, bè cuối ở y = 184 là gờ cố định.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Cho người chơi thấy mất hơi khi lặn và hồi hơi khi chạm túi khí. Sau lần thử ngắn ở đây, C17 buộc đi xa hơn dưới vách kính.

Cần qua C15, đạt E3 và tổng 50 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−271, 85), O là lỗ phải (380, 210) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy. Dấu ~ chỉ mặt nước ban đầu.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                                                 │
│                                                 O
│                  3                              │
│      S                                          │
│                                                 │
│~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~│
│                                  2              │
│                                                 │
│                                                 │
│                                                 │
─────────────────────1─────────────────────────────
```

Đơn vị mm, x sang phải từ −380 tới 380, y hướng lên từ −300 tới 500. Mặt nước y = 7. Bờ trái rộng 210 tại (−271, 40). Bệ khí rộng 176, bè trên rộng 173.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Van (−55, −300) | Bật chéo xuống đáy. | Van phát một xung hướng lên phải. Trước khi đến túi khí có thể trở về bờ ban đầu. |
| 2. Túi khí (148, −72) | Đáp lên bệ có bọt. | Bệ nâng 148 tới y = 76 trong 0,88 s. Thanh khí đầy lại. |
| 3. Bè (−89, 184) | Đổi hướng lên trái, đáp bè. | Cửa bên phải mở. Trượt khỏi bè thì quay lại bệ khí. |
| O | Bật qua lỗ phải sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử lấy hơi ở mặt nước và dùng kính làm điểm tựa sau xung đầu. Không được bỏ qua bệ khí.

Khi cạn hơi, COghe trở về điểm đầu hoặc trạm đã chốt gần nhất sau khi bệ dừng. Các điểm hồi lần lượt là đầu phòng trên bờ trái, sau đó là bệ khí di động. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) điều khiển 1 bệ động theo hành trình ở mục 4. Chờ bệ dừng trước khi tính chốt mới hoặc mở cửa. Sức bền cho 5–7 giây dưới nước. Trồi lên hoặc vào túi khí sẽ hồi đầy.

Khi tải lại vé, [AirStop](../../../../../Studies/PetLife/Assets/TankChamber.cs) phục hồi chốt và vị trí bệ ở trạm khí đã lưu. Mốc của phòng này là 2 (bệ khí). Retry chủ động đặt lại trạm.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Bọt và thanh khí](../../../../../Studies/PetLife/Assets/World/TankArt.cs) báo độ ngập, thanh khí chuyển vàng dưới 25%. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C16 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C16.png).

## 7. Độ khó và ngân sách runtime

3 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **4 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Cạn hơi ngay trước lúc bệ nâng, hoặc lướt ngang túi khí mà chưa đáp bệ. Đo chi phí tiếp xúc của 32 hạt, bệ động, nước và bọt cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=16` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C15 → C16 → C17. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS116.unity` cùng `Room16.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 16, chỉ số trong game 15. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Kiểm tra đường tới C17 qua bản đồ. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
