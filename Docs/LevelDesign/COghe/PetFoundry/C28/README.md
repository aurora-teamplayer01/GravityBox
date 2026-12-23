# C28 · Dây chuyền / Lockstep

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C28) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c28`, save 28, cảnh `COgheSlimeS128.unity`, `Room28.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Phối hợp nhịp** · Dừng đúng toa để in, rồi nhả chính toa đó làm bệ trung chuyển qua hai vòi. Sau C27, cần E5 với tổng tối thiểu 230 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 7434 × 2600 mm, gốc dưới trái. Tâm thân ban đầu (6380, 197), cửa (7434, 1010). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P31 · e7 | 5193, 1960 | – |
| P32 · f7 | 5687, 1840 | 494 |
| P33 · g6 | 6201, 1640 | 514 |
| P34 · h5 | 6735, 1420 | 534 |
| P35 · i4 | 7289, 1200 | 554 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C28](route.svg)

Rộng 6760 × cao 2610 mm. Gốc đáy trái · xuất phát h0 · (6180, 220) · lấy trợ lực 82 · (3030, 840) · tâm lỗ (6760, 1460). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `h0 g1 f1 e2 d2 c1 b1 a2 92 → nghỉ → 82 73 63 52 42 32 21 11 02 → nghỉ → 13 24 34 45 55 65 75 86 96 → nghỉ → a6 b5 c5 d6 e7 f7 g6 h5 i4`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `c1 21 f7`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Ghim toa | In nêm, chạm má phanh khi toa đã về vạch sáng. | G0 → G1 khi đủ `f1 d2 92` | Toa hãm hết tốc độ rồi bàn in mới thò ra. | Hứng về đầu |
| 2 · In một chìa | Bám bàn in chìa rồi lựa lúc chổi lùi để chạm ổ bên kia đường ray. | G1 → G2 khi đủ `73 32` | Nêm rút sau khi ổ nhả chốt. Toa chạy ra ga trái. | Giữ 92 |
| 3 · Hai màn nhiệt | Cưỡi toa qua quạt A, xuống hốc mát rồi vượt quạt B lệch nửa chu kỳ. | G2 → G3 khi đủ `11 13 96` | Phía sau hốc, hai vòng chỉ nhiệt không bao giờ cùng lấp đầy. | Giữ 02 |
| 4 · Gọi lại toa | Đạp nút tầng cao, đón toa trở về ở ga trên và bật ra cửa thấp bên phải. | G3 → G4 khi đủ `b5 d6` | Chốt ga đứng yên, mũi toa rút khỏi trục cửa. | Giữ 96 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

Một tuyến qua các chốt. Thử đủ cả nhịp chờ an toàn lẫn đi liên tục. Có thể đổi điểm đáp trên kính giữa các chốt.

**Nhựa giữ dấu ở 82**, tác dụng gần 52. Bảo vệ chìa khỏi chổi tại 52. Không tự phanh toa và không vô hiệu hoá hai quạt. **Bỏ qua viên** · Chờ ở bàn in 73 đến khi chổi chui vào khe, bật qua từ 63. Hốc cạnh toa in lại miễn phí.

**Phục hồi** · Bỏ lỡ ga thì nhảy vào đĩa sát ga để gọi toa cùng chiều. Hãm toa khi đang có vật cản phải dừng ở vị trí an toàn, không khóa chuyển động của thân. Điểm nghỉ sau ba pha tại 92 · (3380, 840) → 02 · (230, 840) → 96 · (3380, 2080). Không có pha ngạt hoặc cắn. Nhiệt đầy trả về hốc mát. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| f1 · (5480, 530) | Nguồn | Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị. |
| d2 · (4780, 840) | Khuôn nêm | Đế 240 mm in nêm. Một góc nhô ra đánh dấu mặt tì. |
| b1 · (4080, 530) | Toa | Mặt 280 mm, trượt 330 mm trong 1,1 s. Bàn gọi ở cả hai đầu, không điều khiển bằng chạm. Cùng toa A ở ba ga, chuyển tầng qua ray hồi khi toa rỗng. |
| 92 · (3380, 840) | Rãnh | Rãnh 220 mm nhận nêm hoặc kiện đúng ID theo mạch. Đẩy chốt 32 mm. |
| 73 · (2680, 1150) | Khuôn chìa | Đế 240 mm in chìa. Tối đa một dấu, giữ nguyên khối lượng. |
| 52 · (1980, 840) | Chổi rửa | Quét 160 mm trong 1,0 s, rút 0,5 s, nghỉ 2 s. Chỉ gỡ dấu một lần mỗi lần vào. |
| 32 · (1280, 840) | Ổ chìa | Ổ 220 mm chấp nhận mặt chìa lệch tối đa 30°. Khép viền rồi xóa dấu. |
| 11 · (580, 530) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 13 · (580, 1150) | Toa | Mặt 280 mm, trượt 330 mm trong 1,1 s. Bàn gọi ở cả hai đầu, không điều khiển bằng chạm. Cùng toa A ở ba ga, chuyển tầng qua ray hồi khi toa rỗng. |
| 34 · (1280, 1460) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| 55 · (1980, 1770) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| 75 · (2680, 1770) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| 96 · (3380, 2080) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| b5 · (4080, 1770) | Toa | Mặt 280 mm, trượt 330 mm trong 1,1 s. Bàn gọi ở cả hai đầu, không điều khiển bằng chạm. Cùng toa A ở ba ga, chuyển tầng qua ray hồi khi toa rỗng. |
| d6 · (4780, 2080) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| g6 · (5830, 2080) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C28`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +957 XP lần đầu · +319 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 35 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 88–154 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | nhiệt 2.4 s | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Qua hai ga, hãm toa một lần. Lần 2 · Đón lại đúng toa vừa thả, không cần gọi thêm. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 2 trường hợp tuyến và booster, 22 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Đổi pha khi đang ở ga xa, lệch ray, trượt qua chổi rồi khôi phục từ bàn in. Chỉ được tồn tại một toa.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn hai màn nhiệt, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C29. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
