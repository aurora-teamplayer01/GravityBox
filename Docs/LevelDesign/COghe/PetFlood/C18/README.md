# COghe · C18 · Float Ferry

**Mẫu 4 · Pet Life · C18** · `coghe.pet.c18` · `COgheSlimeS118.unity` · `Room18.asset` · lưu bài `1/17`. Codex, 21/12/2026, bản thử macOS. [Đối chiếu bản đảo hướng](../../../../Verification/COghePetLife/GlassRoutes/README.md) · [Bản 3](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P19 và P20 cách nhau 425 mm theo chiều ngang. Có dòng ngược từ P8 tới P9. Sau P5, nước dâng từ 374 lên 500 mm trong 19 giây. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Khiên đỡ từng cú cắn của cá sọc. Hết hơi hoặc bị cắn khi hết khiên thì chờ Retry và giữ vé. Mốc khí chỉ khôi phục khi mở lại một lượt còn sống.

Cởi neo, điều phao ngang, đón lượt về rồi lên vách để mở chuyến dài. Lặn qua vách thứ hai, đổi thang và leo dọc bể. Phao dùng ray chữ L. Khi lặn qua đáy vách x 2156, lấy đà từ trạm khí thứ bảy, đi sát đáy.

Đã vượt C17, đạt E3 và 50 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Khôi phục mốc khí 1, 2, 3, 5, 7, 9, 12 trong vé hiện tại. Thử lại đặt lại mạch.

Phòng rộng **4720 × 2450 mm**. Độ sâu ban đầu 374 mm. Tọa độ (x, y) tính từ đáy trái sau khi áp dụng phép đổi x thành chiều rộng trừ x trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (4611, 45), cửa trái (0, 1820). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 4247, 136 | Bệ trên ray 1 · khí | Ray 1 lên 351 |
| 2 | 3840, 359 | Bệ · khí | Ray 1 sang trái 812 |
| 3 | 3435, 487 | Bệ trên ray 1 · khí | Ray 1 sang phải 821 |
| 4 | 4720, 703 | Vách phải · hẹn giờ | Đổi chốt |
| 5 | 4256, 487 | Bệ trên ray 1 · khí | Ray 1 sang trái 1132 |
| 6 | 2783, 0 | Đáy | Đổi chốt |
| 7 | 2394, 116 | Bệ · khí | Đổi chốt |
| 8 | 1979, 0 | Đáy | Đổi chốt |
| 9 | 1628, 185 | Bệ trên ray 2 · khí | Ray 2 lên 358 |
| 10 | 1256, 742 | Bệ | Đổi chốt |
| 11 | 879, 487 | Bệ | Đổi chốt |
| 12 | 488, 225 | Bệ · khí | Đổi chốt |
| 13 | 0, 307 | Vách trái | Đổi chốt |
| 14 | 375, 518 | Bệ | Đổi chốt |
| 15 | 0, 758 | Vách trái · hẹn giờ | Đổi chốt |
| 16 | 370, 992 | Bệ | Đổi chốt |
| 17 | 760, 1244 | Bệ | Đổi chốt |
| 18 | 1160, 1496 | Bệ | Đổi chốt |
| 19 | 1563, 1740 | Bệ | Đổi chốt |
| 20 | 1138, 1966 | Bệ trên ray 3 | Ray 3 sang trái 420 |
| 21 | 300, 1456 | Bệ | Đổi chốt |
| 22 | 649, 1693 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Đường qua 22 chốt và cửa cần 23 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Phao hàng** · `coghe.pet.c18` · Pet Life / Flood Lab · C17 → C18 → C19. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Bến giữa và dải trái gọi phao theo thứ tự. Mỗi tín hiệu chỉ có tác dụng một lần.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Điều cùng một phao đến nhiều vị trí, đổi giữa bến và vách có giới hạn bám. C19 dùng lại kỹ năng đón vật chạy trên ray.

Cần qua C17, đạt E3 và tổng 50 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−381, −255), O là lỗ phải (490, 210) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy. Dấu ~ chỉ mặt nước ban đầu.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                                                 │
4         5                              3        O
│                                                 │
│                                                 │
│                            2                    │
│~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~│
│                                                 │
│                1                                │
│                                                 │
│     S                                           │
───────────────────────────────────────────────────
```

Đơn vị mm, x sang phải từ −490 tới 490, y hướng lên từ −300 tới 500. Mặt nước y = −18. Phao rộng 182, lên tới y = 193 rồi chạy ngang. Bến giữa rộng 166, dải trái dài 218.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Phao (−164, −111) | Đáp phao để nhả neo. | Phao lên 304 trong 1,09 s. Bám lại mặt trên nếu trượt. |
| 2. Bến (83, 16) | Đáp bến giữa. | Phao sang phải 478 trong 1,28 s tới x = 314. |
| 3. Phao (314, 193) | Đón phao từ bến. | Phao trở trái 493 trong 1,43 s tới x = −179. |
| 4. Dải (−490, 207) | Bật lên dải trái. | Phao đi thêm 110 sang trái trong 0,88 s. Rời dải trước vạch cuối. |
| 5. Phao (−289, 193) | Bật trở lại phao. | Phao chạy 610 trong 1,69 s tới x = 321. Dừng mới mở cửa. |
| O | Bật qua lỗ phải sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử dùng vách phải lấy đà trước khi đón phao ở bước 3. Chờ phao ở vị trí cũ không được làm phao tự đổi chiều.

Khi cạn hơi, COghe trở về điểm đầu hoặc trạm đã chốt gần nhất sau khi bệ dừng. Các điểm hồi lần lượt là điểm đầu → phao → bến giữa → phao. Khi phao dịch chuyển, điểm hồi gắn với mặt phao. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) điều khiển 1 bệ động theo hành trình ở mục 4. Chờ bệ dừng trước khi tính chốt mới hoặc mở cửa. Dải ba vạch nhả sau 2,8–4,2 giây tùy Sức mạnh. Sức bền cho 5–7 giây dưới nước. Trồi lên hoặc vào túi khí sẽ hồi đầy.

Khi tải lại vé, [AirStop](../../../../../Studies/PetLife/Assets/TankChamber.cs) phục hồi chốt và vị trí bệ ở trạm khí đã lưu. Mốc của phòng này là 1, 2, 3 và 5 (phao, bến giữa và hai lượt đón phao). Retry chủ động đặt lại trạm.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Bọt và thanh khí](../../../../../Studies/PetLife/Assets/World/TankArt.cs) báo độ ngập, thanh khí chuyển vàng dưới 25%. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C18 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C18.png).

## 7. Độ khó và ngân sách runtime

5 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **6 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Cạn hơi trong lúc phao chạy hoặc trượt khỏi dải trước lần đón cuối. Đo chi phí tiếp xúc của 32 hạt, bệ động, nước và bọt cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=18` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt. Đã thử cạn hơi và trở về trạm an toàn.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C17 → C18 → C19. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS118.unity` cùng `Room18.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 18, chỉ số trong game 17. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Kiểm tra đường tới C19 qua bản đồ. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
