# COghe · C11 · Last Grip

**Mẫu 3 · Pet Life · C11** · `coghe.pet.c11` · `COgheSlimeS111.unity` · `Room11.asset` · lưu bài `1/10`. Codex, 21/12/2026, bản thử macOS. [Hồ sơ chung và phép thử](../../../../Verification/COghePetLife/Tide/README.md).

## Tuyến đang chơi

**22/12/2026** · Đã giãn đoạn cuối. Tâm P12 và P13 cách nhau 390 mm theo chiều ngang. Xem [bố trí và phép thử mới](../../PetFoundry/TIDES.md). Các số đo cũ thuộc phiên bản trước. Xem [trợ lực đang dùng](../../PetFoundry/EARLY.md).

**[Luật sao và sinh vật](../../../../Verification/COghePetLife/Reef/README.md)** · Cả ba sao là mục tiêu phụ. Thưởng 3 Drops khi đủ sao và thoát. Ký sinh trùng bò trên kính. Chạm viên thuốc để hồi lực bật.

Bám dải hổ phách hai lần ở chân vách, rơi có chủ đích xuống nút đáy rồi leo đổi phía qua hẻm đến cửa. Mỗi dải chỉ giữ 2,8–4,2 giây. Hãy chuyển hướng ở bệ nghỉ thay vì cố nhắm xuyên bệ.

Đã vượt C10, đạt E2 và 30 điểm huấn luyện tổng cộng. Thắng mới nhận 20 XP. Phòng khô, không có trạm khí. Thử lại đặt lại mạch.

Phòng rộng **3600 × 2000 mm**. Tọa độ (x, y) tính từ đáy trái như trong [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Đầu phòng (109, 45), cửa phải (3600, 1290). Vị trí dưới đây là điểm đón trước khi cơ quan chạy. Camera đi theo thân và cố định khi kéo.

| Chốt | Tâm (mm) | Bề mặt | Hành động sau khi chạm (mm) |
| ---: | --- | --- | --- |
| 1 | 0, 307 | Vách trái · hẹn giờ | Đổi chốt |
| 2 | 423, 432 | Bệ | Đổi chốt |
| 3 | 0, 710 | Vách trái · hẹn giờ | Đổi chốt |
| 4 | 449, 898 | Bệ | Đổi chốt |
| 5 | 862, 660 | Bệ | Đổi chốt |
| 6 | 1212, 0 | Đáy | Đổi chốt |
| 7 | 1554, 246 | Bệ | Đổi chốt |
| 8 | 1854, 500 | Bệ | Đổi chốt |
| 9 | 1498, 730 | Bệ | Đổi chốt |
| 10 | 1850, 980 | Bệ | Đổi chốt |
| 11 | 2260, 1210 | Bệ | Đổi chốt |
| 12 | 2640, 952 | Bệ | Đổi chốt |
| 13 | 3030, 672 | Bệ | Đổi chốt |
| 14 | 3600, 875 | Vách phải · hẹn giờ | Đổi chốt |
| 15 | 3156, 1140 | Bệ | Mở cửa |

**Nghiệm thu trên Mac.** Đường qua 15 chốt và cửa cần 16 cú trên lượt thử 30 và 60 Hz. Đã thử thêm 10 cú kéo tự do. Chưa đo độ khó với người chơi hoặc chi phí trên máy thật. Thông số, hình và số lần bật ở bản 2 dưới đây là tài liệu lịch sử.

<details><summary>Bản 2 · phòng nhỏ trước khi mở rộng</summary>

<!-- V2 -->
## 1. Định danh, phạm vi và trạng thái

**Chỗ bám cuối** · `coghe.pet.c11` · Pet Life / Flood Lab · C10 → C11 → C12. Hồ sơ 2, Codex, 19/12/2026, bản làm việc trên `978076a5`.

[Thiết kế chương](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

Đã có bố trí [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) cho bản thử. Đã qua phòng trong [bản thử macOS](../../../../Verification/COghePetLife/FloodLab/README.md). **So với phác thảo** — Gờ đặt hơi lệch phải so với tâm. Đáy là sàn kính cho phép bật lại, chưa có máng tự chuyển về điểm đầu.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Sau Reactor Run, tập rời dải hổ phách trước khi ba vạch tắt. Gờ ở giữa cho người chơi thời gian ngắm lại trước khi đổi vách ở C12.

Cần qua C10, đạt E2 và tổng 30 điểm luyện tập, đủ sức vào phòng. Cần thử với chỉ số vừa đủ mở phòng, không mua đồ hỗ trợ. Thắng lần đầu chỉ cộng **20 XP**.

## 3. Phác thảo, hình học, camera và thao tác

Sơ đồ chính diện v1, gần đúng. S là điểm đầu (−251, −255), O là lỗ phải (360, 210) bán kính 46. Số là thứ tự chạm, theo vị trí đón trước khi bệ chạy.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
3                                                 │
│                                                 O
│                                                 │
│                                                 │
1                                                 │
│                                                 │
│                           2                     │
│                                                 │
│                                                 │
│       S                                         │
───────────────────────────────────────────────────
```

Đơn vị mm, x sang phải từ −360 tới 360, y hướng lên từ −300 tới 500. Gờ rộng 194 ở (45, −62). Dải thấp dài 236 và chốt cao dài 167 cùng ở vách trái.

Kính không phủ bám được, kể cả trên trần. Mặt trên gờ cố định cho phép nghỉ, cạnh và đáy gờ trơn. Không xoay hộp. Khi đã bám, kéo ngược hướng bật rồi thả, kể cả ngoài vùng bắt đầu. [Camera](../../../../../Studies/PetLife/Assets/World/GlassFollow.cs) giữ khung khi ngắm và theo thân lúc bay.

## 4. Lời giải, kết thúc và phục hồi

| Thứ tự và tâm đích (x, y) | Thao tác | Phản hồi và cách lấy lại đà |
| --- | --- | --- |
| 1. Dải trái (−360, 18) | Bật chếch trái lên dải. | Ba vạch đếm thời gian. Nếu trượt, lấy đà lại từ đáy. |
| 2. Gờ (45, −62) | Bật xuống về bên phải, đáp mặt trên. | Gờ sáng bạc hà. Hụt gờ thì dùng sàn làm điểm bật. |
| 3. Chốt (−360, 292) | Bật lên trái, tì vào chốt cao. | Cửa mở. Từ mép trái lấy đà sang phải. |
| O | Bật qua lỗ phải sau khi mở. | Chỉ chốt thắng khi đủ 32 hạt ra ngoài và đã thu đủ sao nếu chơi thử thách. |

**Tuyến thử thêm** — Thử lấy đà từ vách phải giữa gờ và chốt cao. Chạm chốt trước khi đáp gờ không được mở cửa.

Rơi hụt thì dùng sàn hoặc gờ để ngắm lại, chốt đã sáng vẫn giữ. Khi mắc góc, thử bật ra xa rồi dùng Retry nếu cần. Retry đặt lại cơ quan, giữ vé và sao của lượt. Không có cổng chuyển, tách thân hay điều kiện thua riêng.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

[GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) chỉ chốt đích kế tiếp khi ít nhất hai hạt tì đúng mặt. [TankChamber](../../../../../Studies/PetLife/Assets/TankChamber.cs) xử lý tiếp xúc đặc biệt. Cửa mở khi đủ chốt. Dải ba vạch nhả sau 2,8–4,2 giây tùy Sức mạnh.

## 6. Hình ảnh, animation và phản hồi

[Đích](../../../../../Studies/PetLife/Assets/World/GlassCircuitArt.cs) chuyển từ xám xanh sang vàng khi hoạt động, rồi xanh bạc hà kèm dấu ✓. [Cơ quan](../../../../../Studies/PetLife/Assets/World/TankArt.cs) vẽ theo vị trí vật lý. Kiểm tra mũi tên sát biên và tiếng chạm kính. Thắng có âm thanh và bảng XP. [Ảnh C11 trên Mac](../../../../Verification/COghePetLife/FloodLab/images/C11.png).

## 7. Độ khó và ngân sách runtime

3 chốt theo thứ tự, một cơ thể. Lượt giải tự động ở 60 Hz cần **4 cú bật**. Chưa đo thời gian và tỷ lệ thử lại của người chơi. **Điểm cần thử kỹ** — Dải hết giờ lúc đang kéo và hạt ở góc dưới gờ. Đo chi phí tiếp xúc của 32 hạt, kính và tín hiệu cùng khung hình. Mục tiêu 60 FPS, không cấp phát đều mỗi khung.

## 8. Chơi thử và hồi quy

- Đã qua bằng [kéo thả tự động trên Mac](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) với `PET_ROOM=11` ở 60 Hz (chỉ số thấp) và 30 Hz (chỉ số cao). Đã thử thêm 10 cú bật tự do tìm góc kẹt. Đã thử hết thời gian bám dải và trượt xuống.
- Cần thử thêm khi tạm dừng giữa lúc ngắm, thả ngoài khung, đi sai thứ tự, bám nóc và thử đường phụ. Kiểm tra hạt sót, chốt bị bỏ qua, camera và HUD ở 430 × 932 và 768 × 1024. Ghi thao tác đầu của người mới.
- Đối chiếu cả tuyến C10 → C11 → C12. Ghi rõ các pha không thể đi tiếp.

## 9. Bằng chứng hiệu năng trên thiết bị

Chưa đo trên điện thoại. Cần ghi máy, OS, bản build, cấu hình và số lượt tại [Flood Lab](../../../../Verification/COghePetLife/FloodLab/README.md). So cùng cảnh sau làm nóng, ở E0 và E10, nêu p50/p95/p99/max, CPU/GPU, GC, bộ nhớ và nhiệt khi chạy dài.

## 10. Tích hợp, tương thích và nghiệm thu

[LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo `Assets/Playable/COgheSlimeS111.unity` cùng `Room11.asset` từ bản sao S1. [Hồ sơ v12](../../../../../Studies/PetLife/Assets/Model/README.md) lưu mã 11, chỉ số trong game 10. [PetCampaign.sh](../../../../../Tools/Tests/PetCampaign.sh) đã kiểm tra vé, XP một lần, vòng ôn và đọc hồ sơ cũ ở tầng dữ liệu. Kiểm tra đường tới C12 qua bản đồ. Khi hồi quy, kiểm tra cả scene S1 gốc. Đã qua trên macOS, chưa nghiệm thu thiết bị thật.

</details>
