# C23 · Chìa chìm / Sunken Lock

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C23) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c23`, save 23, cảnh `COgheSlimeS123.unity`, `Room23.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại cùng bình oxy. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Phối hợp** · Giữ dấu chìa qua lần lặn, dùng lần nổi lên để đẩy phao thay vì quay về bờ cũ. Sau C22, cần E4 với tổng tối thiểu 120 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 6336 × 2450 mm, gốc dưới trái. Tâm thân ban đầu (200, 997), cửa (6336, 1420). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P25 · d6 | 4140, 1150 | – |
| P26 · e5 | 4574, 1340 | 434 |
| P27 · f4 | 5028, 1090 | 454 |
| P28 · g4 | 5502, 1250 | 474 |
| P29 · h4 | 5996, 1300 | 494 |

Đã nâng dãy bệ trên để chừa đường bật cho phao ở nhánh phụ. Tâm bệ theo mm, tính từ đáy trái.

P5 (1925, 1160) · P6 (2270, 1310) · P7 (2615, 1080) · P8 (2275, 905) · P9 (1920, 650).

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C23](route.svg)

Rộng 6410 × cao 2300 mm. Gốc đáy trái · xuất phát 03 · (230, 1150) · lấy trợ lực 54 · (1980, 1460) · tâm lỗ (6410, 1460). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `03 04 15 25 34 44 54 64 → nghỉ → 53 42 32 22 12 11 21 → nghỉ → 31 41 51 61 71 82 93 a4 → nghỉ → b5 c6 d6 e5 f4 g4 h4`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `25 21 e5`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · In trên bờ | Cấp nguồn cho cả máy lẫn bơm rồi chạm khuôn cạnh bờ. | G0 → G1 khi đủ `15 44` | Ổ dưới nước sáng xuyên thành bể, hiển thị cả hốc khí. | Hứng về đầu |
| 2 · Lặn mở cửa | Chui xuống ổ, nghỉ trong hốc, bật vào van đáy rồi nổi vào túi thứ hai. | G1 → G2 khi đủ `42 11` | Khóa gỡ neo phao. Một đường bong bóng đánh dấu lối tới 21. | Giữ 64 |
| 3 · Vượt đàn cá | Chờ ở 21, vượt vùng cá rồi nghỉ. Đẩy phao chở hàng hoặc in phao phụ để lên bờ. | G2 → G3 khi đủ `82 93 a4/72 a4` | Đĩa bờ nhận cùng một tín hiệu cho cả hai cách. | Giữ 21 |
| 4 · Rút neo | Từ bờ bật lên chốt kéo neo cao, chuyển sang cửa ở vách phải. | G3 → G4 khi đủ `c6` | Nước lùi, đường ray thu vào trong kính. | Giữ a4 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

**Phao in** · 71 → 72 → 83 → 94 → a4. Dùng khuôn phụ tại 72 nếu Sáng tạo ≥ 12. Luồng nổi đưa thân qua hai mấu, vẫn cần tì đĩa ở a4.

**Mồi sáng ở 54**, tác dụng gần 41. Đàn có vòng lam ở 41 đuổi muộn 0,6 giây. Ánh sáng nằm lại nơi vòng cũ, oxy vẫn tụt. **Bỏ qua viên** · Dừng ở hốc 21 tới khi cá qua vạch. Lao thẳng từ 31 qua mép vùng cá và nghỉ ở 61.

**Phục hồi** · Sượt ổ thì hốc cạnh ổ giữ dấu và cấp khí. Phao trôi tự quay về bến. Vùng nguy hiểm nằm giữa hai hốc, không gác lên chốt. Điểm nghỉ sau ba pha tại 64 · (2330, 1460) → 21 · (930, 530) → a4 · (3730, 1460). Hết khí hoặc bị cá cắn thì dừng và đợi Retry, giữ vé. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| 15 · (580, 1770) | Nguồn | Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị. |
| 44 · (1630, 1460) | Khuôn chìa | Đế 240 mm in chìa. Tối đa một dấu, giữ nguyên khối lượng. |
| 42 · (1630, 840) | Ổ chìa | Ổ 220 mm chấp nhận mặt chìa lệch tối đa 30°. Khép viền rồi xóa dấu. |
| 22 · (930, 840) | Túi khí | Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước. |
| 21 · (930, 530) | Túi khí | Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước. |
| 11 · (580, 530) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| 41 · (1630, 530) | Cá sọc | Một đàn tuần tra 270 mm. Đánh dấu vùng, không đi vào hốc. Đủ 1,44 s trong vùng cắn thì thua. |
| 61 · (2330, 530) | Túi khí | Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước. |
| 82 · (3030, 840) | Phao | Mặt 280 mm. Nâng theo mặt hoặc piston nổi 280 mm, chốt khi đứng yên. |
| 93 · (3380, 1150) | Kiện | Khối cạnh 180 mm, khóa xoay, có khay chống kẹt và giảm tốc cuối ray. Chỉ đếm khi chạm đế. |
| 72 · (2680, 840) | Khuôn phao | Đế phụ 240 mm nhận Sáng tạo ≥ 12. Có phao mới dùng được dòng nổi tắt đường. |
| a4 · (3730, 1460) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| c6 · (4430, 2080) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| f4 · (5480, 1460) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C23`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +468 XP lần đầu · +156 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 29 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 68–119 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | lặn 3.1 s · gặp cá 0.86 s | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Đổi dấu khi vừa thoát bể. Lần 2 · Qua đàn cá trong một lần lao rồi lấy sao từ bờ. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 4 trường hợp tuyến và booster, 34 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Vào nước khi mang dấu. Rời game tại hốc 22, tiếp tục với cùng chìa nếu chưa mở, hoặc đúng ổ đã sáng.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn vượt đàn cá, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C24. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
