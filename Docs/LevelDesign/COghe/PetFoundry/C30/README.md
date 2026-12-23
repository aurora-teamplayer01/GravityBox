# C30 · Vượt phòng cách ly / Break Quarantine

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C30) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c30`, save 30, cảnh `COgheSlimeS130.unity`, `Room30.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại cùng bình oxy. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Boss** · Tự chọn con đường quen tay nhất. Bể sâu và xưởng in mở cùng một trục hơi dẫn tới kẹo trên mái. Sau C29, cần E5 với tổng tối thiểu 230 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Không chỉ đường hoặc bật gợi ý nghiệm. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 9018 × 3320 mm, gốc dưới trái. Tâm thân ban đầu (980, 212), cửa (2100, 3320). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P34 · 98 | 4475, 2530 | – |
| P35 · 87 | 3957, 2420 | 518 |
| P36 · 77 | 3419, 2510 | 538 |
| P37 · 68 | 2861, 2720 | 558 |
| P38 · 59 | 2283, 2930 | 578 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C30](route.svg)

Rộng 7810 × cao 3230 mm. Gốc đáy trái · xuất phát 01 · (230, 530) · lấy trợ lực 94 · (3380, 1460) · tâm lỗ (1980, 3230). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `01 12 22 32 43 53 62 72 83 94 → nghỉ → a3 b2 c1 d1 e1 f2 g3 h4 i4 j4 → nghỉ → k5 l6 l7 k8 j8 i7 h7 g8 f8 → nghỉ → e8 d7 c7 b8 a8 98 87 77 68 59`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `32 e1/e5 98`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Cấp nguồn | Đẩy thùng vào đối trọng, bật khỏi vạch hổ phách tới bệ chữ Y. | G0 → G1 khi đủ `22 43 83` | Hai tuyến nhìn thấy cùng lúc, cánh quạt trên cao còn tắt. | Hứng về đầu |
| 2 · Chọn sở trường | Lặn xuống lấy van phao hoặc chọn hai khuôn phía trên, về cùng đĩa hợp dòng. | G1 → G2 khi đủ `g3 i4/b6 d6 f5 i5` | Hai nhánh có cùng ký hiệu sao giữa. Một van đủ thắp sáng toàn trục. | Giữ 94 |
| 3 · Đảo trục hơi | Mở van, đón hơi bật lên dải. Nghỉ ở hốc mát, chạm van đổi chiều để leo lên mái. | G2 → G3 khi đủ `k5 k8 g8` | Trục nâng chuyển sang nhịp xả ngang, đường về sáng từ phải sang trái. | Giữ j4 |
| 4 · Mở mái | Qua pha nghỉ của vòi cuối, tì chốt gài mái rồi bật qua lỗ về phía viên kẹo. | G3 → G4 khi đủ `87` | Khe mái mở hẳn rồi hiện kẹo phía ngoài. Sau khi tất cả đã qua, COghe khoe hình thái hiện có. | Giữ f8 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

**Xưởng in** · 94 → a5 → b6 → c6 → d6 → e5 → f5 → g6 → h6 → i5 → j4. In nêm ở b6, chặn ray d6. In chìa ở f5, chờ chổi g6 rồi tì ổ i5 để cấp nguồn cùng trục.

**Mồi hoặc Thước ở 94**, tác dụng gần d1, d6. Bật xuống lấy mồi cho cá ở d1, bật lên lấy Thước cho máy in. Tối đa một lựa chọn theo vé, không có menu giữa đường. **Bỏ qua viên** · Giữ đà khi qua cá, hoặc nhìn chổi thu vào rồi dập chìa. Hai nhánh đều có sao thứ hai.

**Phục hồi** · Trước khi khép nhánh được quay về bệ chữ Y và đổi đường. Sau khi khóa, giữ nguồn. Khôi phục bệ khô sau mỗi pha. Retry thủ công vẫn về đầu cùng vé. Điểm nghỉ sau ba pha tại 94 · (3380, 1460) → j4 · (6880, 1460) → f8 · (5480, 2700). Hết khí hoặc bị cá cắn thì dừng và đợi Retry, giữ vé. Nhiệt đầy trả về hốc mát. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| 22 · (930, 840) | Nguồn | Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị. |
| 43 · (1630, 1150) | Kiện | Khối cạnh 180 mm, khóa xoay, có khay chống kẹt và giảm tốc cuối ray. Chỉ đếm khi chạm đế. |
| 62 · (2330, 840) | Đối trọng | Cốc nhận kiện hạ 250 mm. Bàn phía kia nhô lên 250 mm, chốt khi dừng. |
| 83 · (3030, 1150) | Vân bám | Dải 220 mm bám 2,8–4,2 s. Vạch cuối báo trước 0,8 s, khay kính khô ở chân. |
| b2 · (4080, 840) | Túi khí | Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước. |
| d1 · (4780, 530) | Cá sọc | Một đàn tuần tra 270 mm. Đánh dấu vùng, không đi vào hốc. Đủ 1,44 s trong vùng cắn thì thua. |
| e1 · (5130, 530) | Túi khí | Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước. |
| g3 · (5830, 1150) | Phao | Mặt 280 mm. Nâng theo mặt hoặc piston nổi 280 mm, chốt khi đứng yên. |
| i4 · (6530, 1460) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| b6 · (4080, 2080) | Khuôn nêm | Đế 240 mm in nêm. Một góc nhô ra đánh dấu mặt tì. |
| d6 · (4780, 2080) | Rãnh | Rãnh 220 mm nhận nêm hoặc kiện đúng ID theo mạch. Đẩy chốt 32 mm. |
| f5 · (5480, 1770) | Khuôn chìa | Đế 240 mm in chìa. Tối đa một dấu, giữ nguyên khối lượng. |
| g6 · (5830, 2080) | Chổi rửa | Quét 160 mm trong 1,0 s, rút 0,5 s, nghỉ 2 s. Chỉ gỡ dấu một lần mỗi lần vào. |
| i5 · (6530, 1770) | Ổ chìa | Ổ 220 mm chấp nhận mặt chìa lệch tối đa 30°. Khép viền rồi xóa dấu. |
| k5 · (7230, 1770) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| l6 · (7580, 2080) | Trục hơi | Miệng 220 mm cùng chu kỳ quạt. Lực nâng thử 13 m/s² trong vùng cao 300 mm, có hãm đầu trục. |
| k8 · (7230, 2700) | Vân bám | Dải 220 mm bám 2,8–4,2 s. Vạch cuối báo trước 0,8 s, khay kính khô ở chân. |
| i7 · (6530, 2390) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| g8 · (5830, 2700) | Van | Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa. |
| d7 · (4780, 2390) | Quạt nóng | Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s. |
| b8 · (4080, 2700) | Hốc mát | Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi. |
| 87 · (3030, 2390) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| 68 · (2330, 2700) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C30`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +1269 XP lần đầu · +423 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 38 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 96–168 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | lặn 3.5 s · nhiệt 2.8 s · bám 1.95 s · gặp cá 0.96 s | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Thoát bằng lối chưa dùng gần nhất. Lần 2 · Đủ ba sao ở cả hai nhánh qua hai lượt khác nhau. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 4 trường hợp tuyến và booster, 44 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Chạm cả hai bản sao của sao giữa trước khi chốt. Chỉ được hai sao tính cả sao đầu. Không tặng booster thứ hai khi đổi hướng.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn đảo trục hơi, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Kết chương về Home, lưu kỷ niệm và gợi ý ôn. Không gọi C31. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
