# COghe · C19 · Siphon

**Mẫu 3 · Pet Life · C19** · `coghe.pet.c19` · `COgheSlimeS119.unity` · `Room19.asset` · lưu bài `1/18`. Codex, 21/12/2026, bản thử macOS. [Hồ sơ chung và phép thử](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P20 và P21 cách nhau 430 mm theo chiều ngang. Có dòng ngược từ P6 tới P7. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

Nâng cửa phải và hạ nút 22. Hai mép cách nhau 71,5 mm. [Đối chiếu trước và sau](../../../../Verification/COghePetLife/Clearance/README.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Khiên đỡ từng cú cắn của cá sọc. Hết hơi hoặc bị cắn khi hết khiên thì chờ Retry và giữ vé. Mốc khí chỉ khôi phục khi mở lại một lượt còn sống.

Bật khỏi vách xuống xi phông, bám kiện hàng theo dòng xuôi, rồi vượt dòng ngược ở cửa hút trước khi gọi thang cuối. Hai dòng đối nhau. Ngắm qua khe 269 và 274 ở hai vách. Van đáy cuối gọi thang hạ tới sau cú lặn.

Đã vượt C18, đạt E3 và 50 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Khôi phục mốc khí 3, 5, 7, 8, 13, 16 trong vé hiện tại. Thử lại đặt lại mạch.

Phòng rộng **5010 × 2440 mm**. Độ sâu ban đầu 435 mm. Tọa độ (x, y) tính từ đáy trái như trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (109, 445), cửa phải (5010, 2300). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 0, 609 | Vách trái · hẹn giờ | Đổi chốt |
| 2 | 460, 0 | Đáy | Đổi chốt |
| 3 | 869, 144 | Bệ · khí | Đổi chốt |
| 4 | 1218, 205 | Bệ trên ray 1 | Ray 1 sang phải 404 |
| 5 | 2026, 247 | Bệ · khí | Đổi chốt |
| 6 | 2393, 0 | Đáy | Đổi chốt |
| 7 | 2805, 134 | Bệ · khí | Đổi chốt |
| 8 | 3179, 306 | Bệ trên ray 2 · khí | Ray 2 lên 539 |
| 9 | 2829, 1068 | Bệ | Đổi chốt |
| 10 | 3202, 1292 | Bệ | Đổi chốt |
| 11 | 3593, 989 | Bệ | Đổi chốt |
| 12 | 3972, 680 | Bệ | Đổi chốt |
| 13 | 4326, 380 | Bệ · khí | Đổi chốt |
| 14 | 4680, 0 | Đáy | Ray 3 xuống 310 |
| 15 | 5010, 243 | Vách phải | Đổi chốt |
| 16 | 4600, 486 | Bệ trên ray 3 · khí | Ray 3 lên 250 |
| 17 | 5010, 975 | Vách phải · hẹn giờ | Đổi chốt |
| 18 | 4583, 1198 | Bệ | Đổi chốt |
| 19 | 4173, 1416 | Bệ | Đổi chốt |
| 20 | 3767, 1647 | Bệ | Đổi chốt |
| 21 | 4197, 1852 | Bệ trên ray 4 | Ray 4 sang phải 351 |
| 22 | 5010, 2055 | Vách phải · hẹn giờ | Đổi chốt |
| 23 | 4570, 2230 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Đường qua 23 chốt và cửa cần 24 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Xi phông** · `coghe.pet.c19` · Pet Life / Flood Lab · C18 → C19 → C20. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Dòng là xung khi chạm van. Thùng đi một chặng trên ray, chốt cửa hút cần COghe chạm. Chưa có thùng đẩy tự do hay nút gọi lại.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Phối hợp dải yếu, dòng nước và khối hàng. Người chơi phải nhận ra chốt trên vách phải vẫn còn sau khi thùng đã tới đích.

Cần qua C18, đạt E3 và tổng 50 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−471, 85), O là lỗ phải (580, 210) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy. Dấu ~ chỉ mặt nước ban đầu.

```text
───────────────────────────────────────────────────
│               ┃                                 │
│               ┃                                 │
│               ┃                                 │
1               ┃                                 │
│               ┃                                 O
│               ┃                                 │
│    S          ┃                                 │
│               ┃                                 5
│~~~~~~~~~~~~~~~┃~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~│
│                                                 │
│                       3         4               │
│                                                 │
│                                                 │
────────────2──────────────────────────────────────
```

Đơn vị mm, x sang phải từ −580 tới 580, y hướng lên từ −300 tới 500. Mặt nước y = 1. Bờ trái ở (−471, 40). Vách rộng 58 tại x = −198, chân y = −26, hở 274. Thùng 147 × 111.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Dải (−580, 260) | Bật lên dải trái. | Van đáy sáng. Rời dải trước khi ba vạch tắt. |
| 2. Van (−300, −300) | Lao xuống van bên trái vách. | Một xung nước đẩy lên phải. Nếu đụng vách, bật qua khe thấp. |
| 3. Túi khí (−22, −132) | Đáp lên gờ giữa rộng 158. | Hồi hơi. Khối hàng chuyển sang trạng thái nhận tiếp xúc. |
| 4. Thùng (215, −106) | Đáp mặt trên thùng. | Thùng trượt 223 sang phải trong 0,88 s tới x = 438. |
| 5. Cửa hút (580, 39) | Từ thùng bật lên chốt ở vách phải. | Cửa cao hơn trên cùng vách mở. Nếu lỡ chốt, lấy đà lại từ thùng. |
| O | Bật qua lỗ phải sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử theo xung qua khe hoặc lấy đà từ sàn. Va ngang thùng không thay thế lần đáp lên nó.

Khi cạn hơi, COghe trở về điểm đầu hoặc trạm đã chốt gần nhất sau khi bệ dừng. Các điểm hồi lần lượt là bờ trái → túi khí trung tâm. Thùng và cửa hút không đặt điểm hồi. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) điều khiển 1 bệ động theo hành trình ở mục 4. Chờ bệ dừng trước khi tính chốt mới hoặc mở cửa. Dải ba vạch nhả sau 2,8–4,2 giây tùy Sức mạnh. Sức bền cho 5–7 giây dưới nước. Trồi lên hoặc vào túi khí sẽ hồi đầy.

Khi tải lại vé, [AirStop](../../../../../Studies/PetLife/Assets/TankChamber.cs) phục hồi chốt và vị trí bệ ở trạm khí đã lưu. Mốc của phòng này là 3 (túi khí giữa bể). Retry chủ động đặt lại trạm.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Bọt và thanh khí](../../../../../Studies/PetLife/Assets/World/TankArt.cs) báo độ ngập, thanh khí chuyển vàng dưới 25%. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C19 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C19.png).

## 7. Độ khó và ngân sách runtime

5 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **5 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Hạt kẹt giữa thùng và vách phải, quét qua sao khi cứu hộ, hoặc lướt qua chốt cuối. Đo chi phí tiếp xúc của 32 hạt, bệ động, nước và bọt cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=19` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C18 → C19 → C20. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS119.unity` cùng `Room19.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 19, chỉ số trong game 18. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Kiểm tra đường tới C20 qua bản đồ. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
