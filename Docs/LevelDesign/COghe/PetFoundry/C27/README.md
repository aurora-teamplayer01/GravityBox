# C27 · Màn hơi / Updraft

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C27) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c27`, save 27, cảnh `COgheSlimeS127.unity`, `Room27.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Đảo chức năng** · Muốn đi lên, phải chọn đúng luồng vừa học cách tránh. Sau C26, cần E5 với tổng tối thiểu 230 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 7420 × 2880 mm, gốc dưới trái. Tâm thân ban đầu (860, 171), cửa (0, 1540). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P30 · 46 | 2411, 1700 | – |
| P31 · 36 | 1929, 1580 | 482 |
| P32 · 25 | 1427, 1430 | 502 |
| P33 · 15 | 905, 1370 | 522 |
| P34 · 05 | 363, 1450 | 542 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C27](route.svg)

Rộng 6410 × cao 2920 mm. Gốc đáy trái · xuất phát 11 · (580, 530) · lấy trợ lực 61 · (2330, 530) · tâm lỗ (0, 1770). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `11 21 32 42 51 61 72 82 → nghỉ → 93 a4 b5 c5 d4 e3 f3 g4 h5 h6 → nghỉ → g7 f7 e6 d6 c7 b8 a8 98 → nghỉ → 88 77 67 57 46 36 25 15 05`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `32 e3 36`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Đón hơi | Mở van sàn. Bật vào cột đang lên để tới bậc nghiêng. | G0 → G1 khi đủ `21 42` | Vệt hạt đi thẳng đứng trên trục, không thổi ngược như quạt ngang. | Hứng về đầu |
| 2 · Đổi trục | Rời dải đầu, chạm van thứ hai. Cưỡi luồng mới tới dải góc phải. | G1 → G2 khi đủ `93 d4` | Ống cũ tắt khi đầu mới có áp. | Giữ 82 |
| 3 · Tắt đường nâng | Vượt mép, nhảy lên van đảo, chuyển chính đường hơi đã nâng thành nhịp nghỉ ở cầu trên. | G2 → G3 khi đủ `h5 g7 a8` | Lá chỉ chiều quay sang trái, tay van đứng yên ở vị trí khóa. | Giữ h6 |
| 4 · Qua lúc lặng | Chờ cửa sổ nghỉ rồi bật xuyên màn ngang, trượt dưới gờ về cửa trái. | G3 → G4 khi đủ `25` | Vòng chỉ nhiệt tắt ở hốc cuối, cửa mở khi chốt về vị trí. | Giữ 98 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

Một tuyến qua các chốt. Thử đủ cả nhịp chờ an toàn lẫn đi liên tục. Có thể đổi điểm đáp trên kính giữa các chốt.

**Gel bám ở 61**, tác dụng gần 93. Gia hạn một lần trên dải 93, đủ để nhìn thấy van hạ qua mép kính. **Bỏ qua viên** · Đợi nhịp xả ngay bệ 61. Bật theo hơi, tì dải rồi rời ngay khi van lộ.

**Phục hồi** · Bật sớm rơi vào bể hứng khô, vách dốc đưa về bệ van trước cột tương ứng. Không yêu cầu đổi hướng giữa không trung. Điểm nghỉ sau ba pha tại 82 · (3030, 840) → h6 · (6180, 2080) → 98 · (3380, 2700). Không có pha ngạt hoặc cắn. Nhiệt đầy trả về hốc mát. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| 21 · (930, 530) | Nguồn | Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị. |
| 42 · (1630, 840) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| 72 · (2680, 840) | Trục hơi | Miệng 220 mm cùng chu kỳ quạt. Lực nâng thử 13 m/s² trong vùng cao 300 mm, có hãm đầu trục. |
| 93 · (3380, 1150) | Vân bám | Dải 220 mm bám 2,8–4,2 s. Vạch cuối báo trước 0,8 s, khay kính khô ở chân. |
| b5 · (4080, 1770) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| d4 · (4780, 1460) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| f3 · (5480, 1150) | Trục hơi | Miệng 220 mm cùng chu kỳ quạt. Lực nâng thử 13 m/s² trong vùng cao 300 mm, có hãm đầu trục. |
| h5 · (6180, 1770) | Vân bám | Dải 220 mm bám 2,8–4,2 s. Vạch cuối báo trước 0,8 s, khay kính khô ở chân. |
| g7 · (5830, 2390) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| e6 · (5130, 2080) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| c7 · (4430, 2390) | Trục hơi | Miệng 220 mm cùng chu kỳ quạt. Lực nâng thử 13 m/s² trong vùng cao 300 mm, có hãm đầu trục. |
| a8 · (3730, 2700) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| 77 · (2680, 2390) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| 57 · (1980, 2390) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| 25 · (930, 1770) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 15 · (580, 1770) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C27`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +831 XP lần đầu · +277 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 34 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 84–147 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | nhiệt 2 s · bám 1.7 s | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Bật lên dải ngay nhịp hơi đầu đã chọn. Lần 2 · Đổi trục không cần gọi lại van. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 2 trường hợp tuyến và booster, 18 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Lỡ cột thứ hai ở ba góc khác nhau. Van phải gọi lại được từ bệ dưới, không cần gel.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn tắt đường nâng, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C28. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
