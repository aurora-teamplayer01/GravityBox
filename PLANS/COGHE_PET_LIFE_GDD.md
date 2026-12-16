# COghe · Nuôi một sinh vật biết nhớ

**Game Design Document 1.0 · 16/12/2026 · Nhánh `codex/coghe-pet-life` · Nền phát hành `5bdd3701`**

> Lúc mới nở, COghe đỡ quả bóng của tôi bằng bụng rồi lăn kềnh. Hai tháng sau, nó tự lôi chính quả bóng ấy ra, mở một đôi cánh khổng lồ và hứng bóng bằng chiếc túi nhỏ ở cánh trái. Tôi biết cái túi ấy từ đâu mà có. Hồi bé, nó toàn đón trượt những cú tôi ném lệch trái.

Đích thiết kế là để người chơi kể được một chuyện tương tự về **con của mình**. Bằng chứng tốt nhất là hai người nuôi cùng một giống, đến cùng cấp, cùng thích một môn, nhưng nhận ra đúng bé của mình khi bỏ màu, tên và mũ.

**Phạm vi tài liệu.** Những lựa chọn dưới đây đã chốt với chủ dự án. Tên game thương mại còn mở. Các giá, số điểm, thời lượng còn lại, tên hình thái và cách gắn đặc điểm là đề xuất để thử. Đã có mô hình tính tiến trình và các bài thử số học. Game Unity trên nhánh này vẫn là bản gốc trong giai đoạn thiết kế.

| Quyết định | Luật sản phẩm |
|---|---|
| Một thú cưng đồng hành | Nuôi một cá thể từ E0 mới nở qua **9 lần** lột xác E1–E9. E1 trong 10 phút đầu, E9 sau khoảng 2–3 tháng chơi đều. Sau E9 giữ nguyên bé |
| Bí mật tuyệt đối | Trước khi xác nhận chỉ hiện điều kiện đã đủ hoặc đang thiếu. Không hình bóng, phần cơ thể sắp mọc, bảng dự đoán, tên họ hoặc gợi ý kết quả |
| Vắng chủ | Vắng chăm ≥72 giờ **và** ít nhất hai chỉ số về 0 thì kiệt sức. Hai lần chăm miễn phí cách nhau ≥60 phút để trở lại. Giữ cá thể, đồ, điểm và ký ức |
| Hình dáng | Bốn môn và cách chăm cùng quyết định cơ thể. Mỗi lần lột xác chốt cấu trúc, màu có thể nhuộm lại. Chơi offline, ưu tiên sự khác biệt dễ nhìn và hành vi riêng |
| Cơ thể mới | Có hành động mới ở nhà, biểu diễn riêng trong bài tập. Lực, khối lượng và va chạm của bài tập giống nhau với mọi hình thái |
| Thoát hộp | Chọn từ **20 màn Slime kéo thả S1–S20**. Không đưa 65 màn Spatial vào game nuôi pet. Nhánh phát hành cũ giữ nguyên |
| Hình ảnh | Một sinh vật mềm từ hạt, phong cách quái vật comic 3D. Có thể ngầu, tinh nghịch hay đáng yêu. Đôi mắt và một dấu riêng đi cùng nó suốt đời |

Đọc cùng [thiết kế cơ thể và album](pet-life/EVOLUTION.md), [bảng cân bằng và cách thử](pet-life/CHECKS.md), [mô phỏng có thể chạy lại](pet-life/balance.cjs). Các tài liệu này áp dụng riêng cho game nuôi pet. Đề án cũ trên main có năm nhu cầu, chỉ số Trí, xem trước và mười lần tiến hoá đã được thay thế trong phạm vi này.

## 1. Một ngày bên COghe

**Lần mở đầu.** Vẫn qua bước riêng tư. Trong phòng thí nghiệm, một giọt mực ngoài hành tinh chạm vào mặt trong của kính. Khi người chơi đặt ngón tay lên, nó cố bắt chước dấu ngón rồi dính luôn vào đó. Mở cửa kính. Từ đây phòng thí nghiệm là nhà. Bỏ qua intro cũng đến cùng trạng thái E0, không sinh thêm cá thể.

**Mỗi lần trở về.** Camera ngang tầm mắt. COghe nhận ra người chơi, nhìn về một đồ vật cụ thể hoặc tự nặn hình thứ mình cần. Chạm vào hình để mang nó tới đúng phòng. Sau khi được chăm, nó tự chọn một cách đáp lại trong 1–2 giây. Người bận có thể dừng ở đây. Người muốn chơi lâu hơn đi tập, lấy tinh thạch, trở về với một cử chỉ vừa học.

**Mỗi lần lớn.** Đủ điều kiện chỉ làm nút tiến hoá sáng lên. Người chơi chọn lúc lột xác, thử lại một trò cũ bằng cơ thể mới rồi mở trang ký ức vừa ghi. Đây là lúc cả ba phần chạm nhau.

### Buổi đầu tiên theo đồng hồ của người chơi

Đo từ lúc vào Home sau thiết lập riêng tư. Không hẹn giờ bắt chờ. Trạng thái đầu theo thứ tự No / Sạch / Năng lượng / Vui là 45 / 45 / 90 / 45. Lần đầu tạm ngưng hao hụt tự nhiên tối đa 10 phút, vẫn trừ tiêu hao do tập. Bảng minh hoạ một đường đi, cho đổi thứ tự.

| Phút | Người chơi làm | Phản hồi và kết quả mẫu |
|---|---|---|
| 0–1 | Chạm bé mới nở, kéo thử một bên má, thả ra | Bé rụt lại, nhào theo ngón. Hai râu khác độ cong, cụm đốm má được lưu từ đầu |
| 1–2 | Bé nặn quả táo. Kéo táo tới miệng | No 45 → 80, +10 XP, Lv2. Mở bốn bài cơ bản. Bé hắt hơi, lộ một vệt bụi |
| 2–3 | Quệt xà bông, xả, lau khô | Sạch 45 → 100, +10 XP. Lúc giũ nước, bé làm bóng lăn khỏi rổ |
| 3–4 | Lăn hoặc búng bóng ba lần | Vui 45 → 85, +10 XP, Lv3. Lưu kiểu đón bóng. Bé có thể hụt mà vẫn vui |
| 4–7 | Chọn hai lượt tập bất kỳ, kể cả cùng một bài | Mỗi lượt thắng +4 điểm chính, +1 phụ, 5 Drops, 1 tinh thạch. Còn 72 / 94 / 66 / 85. Nếu hụt, cho tập lại ngay |
| 7–8 | Thấy các điều kiện đã đủ, giữ nút tiến hoá | Trừ 6 Drops và 2 tinh thạch, lưu E1 rồi mới diễn. Còn 4 Drops. Không tiết lộ gì trước khi chốt |
| 8–10 | COghe tự mang bóng tới. Búng lại như lúc đầu | Lần này bé dùng phần vừa mọc. Trang đầu lưu hai cú đón bóng. Nếu chưa chơi bóng, lấy một món đã dùng thật |

Nếu người chơi vào tập ngay Lv2, kết quả đưa về nhu cầu còn thiếu để đủ Lv3. Nếu bỏ qua trò bóng, không tự tạo ký ức giả. Không chèn quảng cáo, xin đánh giá, ép đặt tên hay chia sẻ trong đoạn này. Nếu chậm hơn 10 phút, người chơi vẫn làm tiếp bình thường.

### Màn hình và điều hướng

- **Home** là mặc định. Trên cùng có chân dung kèm Lv, nút âm thanh/cài đặt và biểu tượng album. Chạm chân dung mở bốn nhu cầu. Ở giữa là COghe thật, cao khoảng nửa vùng nhìn. Bên dưới là ba nơi đến **Care · Train · Evolve**. Đồ chơi ở trong Care và dùng ngay trên sàn nhà.
- **Care** mở ngăn gồm thức ăn, bồn tắm, giường, mặt trời, giỏ đồ chơi. Mỗi lần chỉ gợi ý một việc. Khi nhiều thanh thấp, ưu tiên phục hồi → đói → mệt → buồn → bẩn. Nhấn biểu tượng phòng khác luôn được, trừ lúc ngủ cần xác nhận đánh thức. Đồ mua nằm cùng ngăn sử dụng.
- **Train** có bốn biểu tượng cơ thể. Mỗi môn hiện bài sẵn sàng gần nhất, bài đã mở và chi phí lượt tập. Vẫn xem được khi thiếu điều kiện. Nút khắc phục đưa tới táo hoặc vệt nắng, nhớ đúng bài để quay lại.
- **Evolve** hiển thị bậc hiện tại, điều kiện, số còn thiếu và chi phí. Nếu có thể bấm vào dòng thiếu thì chỉ dẫn tới hoạt động liên quan. Không báo hành động đó sẽ tạo dáng gì. Album chỉ chứa ký ức đã xảy ra.
- Mỗi phòng 3D dùng góc chính diện hơi nhìn xuống mặt bàn, hậu cảnh có chuyển động nhỏ. Vuốt nền trống mới xoay nhẹ phòng. Cử chỉ chạm vào đồ vật theo đồ vật đến lúc thả. Bài Slime cố định góc chính diện. Lệnh UI không xuyên xuống thế giới. Portrait điện thoại và tablet, vùng chạm ≥48 px logic, biểu tượng đi cùng phản ứng, tiếng Anh mặc định.
- **Bận** trong 30–60 giây vẫn chăm được một nhu cầu. **Rảnh** trong 3–6 phút đủ chơi hai lượt. Khi các thanh đều tốt, COghe có thể chủ động làm trò hoặc nằm cạnh người chơi, không dựng thêm việc vặt để lấp thời gian.

## 2. Chăm sóc

### Bốn thanh và một lịch sử chung

Các thanh nằm trong 0–100. Lưu số lẻ, chỉ làm tròn khi hiển thị. Sinh hoạt làm hao hụt dần kể cả khi đóng app. Trừ theo thời gian thực một lần khi mở, về Home hoặc đến mốc hẹn. Một lần tập đã bắt đầu được phép hoàn tất. Nếu một điều kiện không đạt vì số lẻ, UI phải hiện thiếu ít nhất 1 điểm.

| Thanh | Hao mỗi giờ | Mỗi lượt tập tính phí | Hệ quả khi thấp | Đường phục hồi luôn có |
|---|---:|---:|---|---|
| No | 3 | −4 | Dưới 25 không vào tập, bụng reo, hai râu chỉ vào bếp | Táo miễn phí +35 |
| Sạch | 1,5 | −3 | Dưới 35 lấm bụi và hắt hơi ở nhà. Vẫn tập được | Tắm đủ ba bước lên 100 |
| Năng lượng | 1 | −12 | Dưới 12 không vào tập, gục dần, thở phồng xẹp | Phơi nắng +20 mỗi đợt đến 80, ngủ trọn giấc lên 100 |
| Vui | 2 | 0 | Dưới 40 ít chủ động, dưới 20 cần trấn an nếu muốn phối hợp tốt | Vuốt an ủi +20, một trò hoàn chỉnh +40 |

Đủ tập khi Lv và bài đã mở, thức, hết kiệt sức, No ≥25 và Năng lượng ≥12. Đủ sức tiến hoá khi thức, ở nhà, hết kiệt sức và **cả bốn thanh ≥60**. Sạch và Vui có vai trò rõ trong việc lớn lên nhưng không buộc người chơi làm đủ bốn việc trước mỗi lượt.

### Điểm trưởng thành

Mỗi thanh có một bộ đếm riêng cộng lượng phục hồi thật sau khi chặn ở trần. Mỗi 30 điểm hồi cho +10 XP. Giữ phần lẻ từ 0 đến dưới 30. Tối đa hai lần thưởng XP cho mỗi thanh trong 24 giờ trượt. Nếu đã hết lượt, bỏ phần nguyên vượt, vẫn nhận chăm và phản ứng đầy đủ. Ngủ và phơi nắng cùng tính vào Năng lượng. Lặp thao tác khi đã đầy, bấm nhầm, mở cửa hàng, hoàn thành quảng cáo hay thắng một bài tự nó không tạo XP chăm sóc.

Ví dụ, ăn táo khi No 45 cho +35 thật, thưởng 10 XP và còn 5 điểm lẻ. Bánh dâu +75 khi No 80 chỉ tính +20. Người thường chăm sớm vẫn được cộng dồn. Mỗi mốc XP có phản hồi nhỏ, không che nhân vật. Lv1 = 0 XP, Lv2 = 10, từ Lv3 cần tổng `30 + 40 × (Lv − 3)`. Lên Lv không tiêu XP, lột xác không đặt lại Lv.

### Bếp · ăn có khẩu vị

Bàn bếp bằng sứ ấm, tủ kính, cây nhỏ và một đĩa thức ăn. Kéo thức ăn tới gần, mắt nhìn, miệng vươn ra, nuốt rồi diễn. Thả ngoài tầm trả về đĩa. Khi No ≥90, bé lắc đầu, xoa bụng và đẩy đĩa nhẹ về phía chủ. Kiểm tra trước khi mua và lúc nuốt. Chỉ trừ một lần khi được ăn. Món còn trong kho giữ nguyên nếu bé từ chối.

| Món | Lv / Drops | No | Phản ứng thiết kế |
|---|---|---:|---|
| Táo | 1 / miễn phí, không hết | +35 | Ngoạm giòn, hai má tròn, thổi hạt lên thành ngôi sao |
| Bánh táo | 3 / 2 | +50 | Nhắm mắt, hai râu quấn lấy mẩu bánh |
| Kẹo cay | 6 / 3 | +55 | Phồng đỏ, hai cột hơi nhỏ rồi cười |
| Kem | 9 / 3 | +60 | Đông lại một nhịp, rung như thạch |
| Kẹo chanh | 12 / 4 | +65 | Mặt dúm, bật thành giọt tròn rồi nở lại |
| Bánh dâu | 17 / 5 | +75 | Nặn tim từ kem, trượt một vòng quanh đĩa |

Giá thử dùng tiền kiếm trong game. Cùng một món có ít nhất hai cách ăn theo hình thể. Dùng hành vi bắt, kéo gần hoặc tự đút làm dấu nuôi. Táo miễn phí cũng tạo được mọi dấu đó. Không bán riêng cơ thể đẹp.

### Phòng tắm · đúng thứ tự, dễ thao tác

Gạch men sáng, vịt nổi chậm và gương có hơi nước. Khi vào phòng, bé quay phần bẩn về phía tay người chơi. Chỉ tính vùng có thể chạm từ camera. Không yêu cầu cọ dưới nách vây hoặc sau lưng ngoài tầm nhìn.

| Bước | Cử chỉ và điều kiện qua bước | Biểu cảm |
|---|---|---|
| Xà bông | Kéo miếng xà bông trên 3 vùng thân rộng. Vùng đã đủ nổi bọt, không mất khi nhấc tay | Rụt người vì nhột, dùng râu thổi bong bóng |
| Xả nước | Rê vòi qua bọt, trôi ≥85% thì nước cuốn nốt phần khuất | Khép mắt, trượt đầu xuống dòng nước, rung vây |
| Lau khô | Kéo khăn qua hai nửa thân. Chốt Sạch = 100 một lần | Bé chui ra khỏi khăn, giũ giọt nước cuối thành dấu riêng |

Lưu bước và vùng đã xong, cho quay lại giữa chừng. Nếu rời phòng, các nhu cầu vẫn trôi. Chỉ lau khô hoàn tất mới trả kết quả. Dụng cụ sai nhún nhẹ và bé nhìn dụng cụ đúng. Tắm lại khi sạch chỉ để chơi.

### Phòng ngủ và sân nắng · cùng một thanh, hai cách sống

**Ngủ.** Kéo chăn và tắt đèn để bắt đầu một giấc 60 phút. Lưu thời điểm kết thúc kể cả offline. Đóng app, chuyển nền và chạm nhẹ không đánh thức. Khi muốn chơi, hiện thời gian còn lại cùng hai lựa chọn “Let sleep” và “Wake up”. Xác nhận dậy sớm làm mất toàn bộ phần hồi của giấc đó, không xóa năng lượng vốn có ngoài hao tự nhiên. Đến hạn, hồi lên 100 một lần rồi tính hao thời gian còn lại. Đồ chơi và bài tập chỉ được dùng khi thức.

**Tua nhanh.** Đề xuất một quảng cáo thưởng tự chọn hoàn tất giấc thường nếu được phép và có quảng cáo sẵn. Chỉ chốt khi nhận thưởng cho đúng mã giấc. Khi quảng cáo lỗi, bị đóng sớm hoặc mất mạng, đồng hồ vẫn chạy. Giấc đã tự hoàn tất không trả thêm. Giữ nguyên giới hạn tuổi và quyền riêng tư của bản nền. Ẩn lựa chọn khi không đủ điều kiện. Không dùng quảng cáo rút ngắn quá trình phục hồi kiệt sức.

**Nắng.** Trong nhà kính lá đung đưa, kéo thân COghe theo một vệt sáng di chuyển chậm. Tâm thân nằm trong vùng sáng đủ 12 giây cộng dồn thì +20 năng lượng, tối đa 80. Khi ra khỏi vùng, tiếng ngân dừng, số giây giữ nguyên. Vệt sáng rộng tối thiểu 1,5 thân, có đoạn chậm khi đổi hướng. Ban đêm dùng đèn mô phỏng. Cho phép chạm điểm đến nếu khó giữ ngón tay. Từ 0 có thể tập lại sau một đợt nắng nếu đủ các điều kiện khác. Ở 80 trở lên vẫn được chơi, không cộng thêm điểm hồi hay dấu nuôi.

**Màu da.** Ánh nắng làm viền da ấm ngay. Màu lâu dài phụ thuộc tỷ lệ năng lượng hồi thật từ nắng so với giấc ngủ trong kỳ. Thích ngủ thì thiên lạnh, thích chạy theo nắng thì thiên ấm. Lớp nhuộm của người chơi luôn tách khỏi màu gốc. Thay đổi màu hiện tại không tiết lộ kết quả tiến hoá.

### Phòng chơi · bé biết rủ, biết dỗi, biết nhớ

Từ đầu có bóng và vuốt ve. Mỗi lần chơi 10–30 giây. Được tính khi hai bên đã có phản hồi, không cần thắng. Chạm lặp vào vật đang diễn không trả thêm lần. Khi Vui đầy, vẫn chơi được. Thứ bé ghi nhớ là cách hai bên từng chơi.

| Món | Cách có dự kiến | Hai người chơi thế nào | Ký ức có thể trở lại |
|---|---|---|---|
| Bóng | Lv1, tặng | Ba cú lăn sệt hoặc búng bổng | Bên đón quen, độ cao, lần hụt ngộ nghĩnh |
| Trống | Lv4, chơi cùng lần đầu | Gõ hai nhịp, bé đáp một nhịp | Nhịp chào lúc chủ trở về |
| Kèn | Lv7, 8 Drops | Kéo qua ba phím, bé ngân theo | Đuôi ngân theo quãng ngắn hay dài |
| Bong bóng | Lv10, tặng | Chạm giữ để thổi, buông để đỡ | Bé đẩy một bóng đến sát ống kính |
| Con quay | Lv14, 10 Drops | Quệt cho quay, chạm để bé bắt chước | Hướng xoay khi vui |
| Hộp nhạc | Lv18, tặng | Lên dây, vuốt bé theo nhịp | Giai điệu trước giấc ngủ |
| Múa bóng đèn | Lv24, 14 Drops | Rê đèn cho bé nặn hình theo bóng | Hoa văn nó thích phô trên tường |
| Vẽ đôi | Lv34, tặng | Vẽ một nét, bé hoàn thành nét đối xứng | Một nét ở trang album, lưu loại nét thay vì đường tay |
| Dàn nhạc tí hon | Lv44, 20 Drops | Xếp thứ tự trống, kèn, ngân, chơi lại | Nhạc chào sau E7 |

Dùng lại trò “Hiểu COghe” dưới dạng lời mời tự nguyện. Đoán sai thì bé diễn rõ hơn. Không khóa hành trình sau một bài đoán cảm xúc.

**Ảnh hưởng lên điều khiển.** Vui ≥40, bé chủ động vào vị trí và có gợi ý phụ. Vui 20–39, bé nhìn đi chỗ khác, người chơi tự căn nhịp, mất một gợi ý phụ như dấu báo điểm tiếp đất, vẫn có chỉ dẫn thao tác cơ bản. Dưới 20, bé có thể dỗi, làm rơi bóng hoặc nghịch khăn trước lượt. Cho vuốt dịu ngay tại sảnh hoặc bỏ qua và tự chơi. Dấu nhắm cốt lõi, hướng kéo, lực, thời điểm nhận chạm và cửa sổ thành công luôn giữ nguyên. Không giật tay, không tự hủy cú kéo, không phá bài đang chạy. Tắt cơn bực khoá input cũ trong lượt Pet.

### Khi kiệt sức

Kiểm tra **đồng thời** thời gian từ lần chăm hữu ích cuối ≥72 giờ và ít nhất hai thanh bằng 0. Chăm hữu ích là hành động thực sự hồi một thanh, hoặc một trò chơi trọn vẹn cùng bé. Chỉ mở app không tính. Giấc chủ động tính từ khi đắp chăn nếu ngủ trọn, không tạo lần chăm mới ở mỗi lần mở lại. Đếm thời gian thực, xử lý mốc kết thúc giấc trước khi xét cạn thanh.

1. **Phiên 1.** Bé cuộn tròn, vẫn nhận biết chủ. Đưa táo miễn phí cho tới No ≥60, vuốt an ủi và đắp khăn. Bé níu ngón tay rồi ngủ. Lưu trạng thái phục hồi và mốc trở lại sớm nhất sau 60 phút. Khóa tập và tiến hoá. Có thể xem album. Không mất vật phẩm, kỷ niệm hay XP.
2. **Khoảng nghỉ.** Không thể đánh thức, mua lượt bỏ qua hay xem quảng cáo để bỏ qua. Đóng game an toàn. Sau một giờ hồi Năng lượng lên 100 một lần. Bé chờ một lượt chăm thứ hai, không tự mở sảnh tập.
3. **Phiên 2.** Khi trở lại hoặc tiếp tục trong cùng app sau mốc giờ, tắm xong và chơi một lượt. Sau cả hai việc, thanh nào còn dưới 60 thì bù ngay bằng chăm miễn phí. Chẳng hạn Vui có thể còn 58 sau khi chơi, vuốt thêm một lần là đủ. Nếu về muộn, dùng táo và phơi nắng khi cần. Bé đón lại đồ chơi quen, mở tập. Không bắt đầu lại phiên 1 vì về muộn. Tiến trình hai phiên lưu qua đóng/mở ứng dụng.

Không gieo cảm giác tội lỗi. Lời mời “A little care?” kèm hành động cụ thể. Ngày bận chỉ cần một cử chỉ chăm thực sự là có ý nghĩa.

## 3. Luyện tập

**Mỗi trò cần tới thân mềm.** Nếu thay COghe bằng một viên bi mà vẫn chơi giống hệt, phải tìm lại vai trò của bé. Thời lượng mục tiêu 25–60 giây cho bài cơ bản, 60–90 giây cho bài phối hợp. Dạy một động tác, cho lặp ở hoàn cảnh khác, sau đó mới ghép. Không cần thắng mọi bài khó để được tiến hoá.

### Bốn môn cơ bản mở cùng Lv2

| Môn và trò | Động tác chính | Hoàn thành và thử lại | Bài nâng cao | COghe đem gì về nhà |
|---|---|---|---|---|
| Sức mạnh · Đẩy lõi | Giữ để dồn hạt về sau, nhả khi vai phồng tới vạch. Chọn một trong hai phía dồn lực | Đẩy lõi qua ba khấc. Hụt, khớp giữ khấc cũ, nhả lại. Bài đầu không giới hạn thời gian | Đẩy hai kiện lệch trọng tâm, nâng hộp giữ thăng bằng, xếp đệm theo cao độ | Tự lấy vai mở nắp rổ và hích bóng lên |
| Linh hoạt · Thoát hộp | Chạm vùng chơi, kéo ngược hướng muốn đi, thả khi bám để bật | Qua lỗ bằng đủ 32 hạt lõi. Rơi hụt còn được bám lại. Retry khi lạc hướng | Dẹp qua khe, đổi hướng nhờ nảy, cưỡi gió rồi dội vào hốc | Phóng lên bắt bóng cao, trượt qua dưới ghế |
| Sáng tạo · In bóng | Kéo một thuỳ của bé vào các ô sáng liền nhau, vuốt để thu bớt, xoay hình bằng một chạm | Khớp bóng ba bức tường. Thân phải liền. Chỗ dư rung nhẹ trước khi cho trượt qua. Sửa tại chỗ | Cùng diện tích nhưng hai dáng hợp lệ, xoay gương, đổi hình hai lần qua cổng kép | Biến mép thân thành vành rổ, tự nặn hình từng chơi |
| Sức bền · Chở sao | Giữ để bám và cuốn thân quanh giọt sao, nhả để duỗi qua gờ. Đọc nhịp co duỗi theo địa hình | Mang giọt qua ba trạm. Quá căng hoặc hụt thì về trạm gần nhất, không mất sao | Đổi nhịp giữa gờ dài và ngắn, giữ qua luồng gió, chở hai giọt | Cuộn quanh đồ chơi, mở mai nhịp nhàng và hát ru |

Một trò kiểm soát lực tức thời, một trò chọn quỹ đạo, một trò suy nghĩ không gian, một trò giữ nhịp dài. Sức bền là kỹ năng luyện vĩnh viễn. Năng lượng là trạng thái có thể phục hồi. Không lấy một chỉ số thay cho chỉ số kia.

**Các bài tiếp theo.** Lv6 mở biến thể hai tình huống, Lv11 cho chọn cách giải, Lv17 phối hợp hai động tác, Lv25 có một trò thứ hai mỗi môn, Lv34 có hoạt động đôi giữa hai môn, Lv44 mở thử thách tự chọn. Bài mới cần Lv và hoàn thành bài dạy kỹ năng tiền đề trong chính môn đó. Bốn bài gốc vẫn chơi và nhận đủ thưởng. Bốn trò cơ bản vẫn cho 4+1 điểm và Drops sau E9. Mỗi môn có đề nghị chơi lại dựa trên cách tập gần đây, không buộc làm nhiệm vụ ngày.

| Môn | Trò thứ hai | Bài phối hợp tự chọn |
|---|---|---|
| Sức mạnh | Bê thùng bằng hai thuỳ, dịch ngón giữ thùng ngang qua ba bậc | Nén cho vừa khe rồi đẩy kiện hàng. Sức mạnh + Sáng tạo |
| Linh hoạt | Nhún bám ba bề mặt đang lướt qua, tránh vùng trơn | Đổi hướng đón sao và giữ thăng bằng. Linh hoạt + Sức bền |
| Sáng tạo | Tạo một cây cầu từ chính cơ thể để đưa bóng về rổ | Tạo đệm rồi bật vào hốc. Sáng tạo + Linh hoạt |
| Sức bền | Đu qua các vòng, duỗi và cuộn liên tục theo nhịp | Mang hạt sáng qua gờ, húc mở cửa nặng. Sức bền + Sức mạnh |

### Chọn từ 20 bài Slime

Các mã dưới đây lấy từ hồ sơ `Docs/LevelDesign/COghe/SlimeTrial/S*.md` và builder trên [main tại 8223e30e](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Docs/LevelDesign/COghe/SlimeTrial). Đây là danh sách chọn cho sản xuất, chưa đưa scene sang nhánh mới. Mốc mở bên dưới ưu tiên điều kiện tiền đề của từng bài hơn mốc chung.

| Bài | Lv / cần qua | Lý do chọn | Tình huống cần giữ |
|---|---|---|---|
| S1 · Nhà tù kính | 2 / không | Kiểm tra cảm giác kéo và bật trong một màn hình | Có thể thắng với một cú. Thử cả kéo ra ngoài rìa rồi thả |
| S5 · Hành lang khe | 6 / S1 | Thấy thân cao khoảng 6,8 cm dẹp qua khe 3,5 cm | Lấy đủ lực để qua đường hầm, thử cả khi đã mọc cánh |
| S6 · Phòng nảy | 9 / S1 | Dùng miếng đệm xanh để đi tới chỗ đường thẳng không tới | Nảy đổi hướng, không tự bồi lực |
| S13 · Nảy rồi chui | 11 / S5 + S6 | Một cú dội về chui qua khe ngay dưới nơi đứng | Ném hụt vẫn có cách sửa từ sàn |
| S4 · Giếng kính | 14 / S1 | Chuỗi bám so le, camera theo dọc | Lỡ bệ trên, bám lại bệ dưới |
| S11 · Hành lang gió | 17 / S1 | Thử gió ngang trong tình huống dễ sửa | Bám sàn rồi bật vào lại luồng gió |
| S18 · Gió và nảy | 25 / S6 + S11 | Kết hợp gió nâng và nảy vào hốc | Rơi về sàn, vào lại cột gió, không khóa đường |

Bốn bài thử đầu là S1, S5, S6, S13. Giữ S2, S3 và các bài nhiều cơ quan cho đợt sau nếu cần. Hai Boss dài S10, S20 không phải cửa chặn việc nuôi. Khi nhập lại Slime, kiểm kỹ `EndPull` trên main còn nhánh hủy khi thả ngoài vùng. Trong bản Pet, chạm khởi đầu hợp lệ thì giữ quyền kéo đến khi thả, kẹp lực ở trần. Hủy khi hệ điều hành hủy chạm, pause hoặc reset. Lực quá nhỏ và thả lúc đang bay phải có phản hồi rõ.

### Một lượt được tính như thế nào

1. **Xem bài** miễn phí. Kiểm tra điều kiện lần nữa ở hành động hợp lệ đầu tiên. Ghi mã lượt và trừ No 4, Sạch 3, Năng lượng 12 cùng lúc. Xem hướng dẫn hoặc chạm UI chưa trừ. Thoát trước hành động không mất gì.
2. **Trong lượt**, thử lại cùng bài sau hụt hoặc chọn Retry miễn phí, giữ mã lượt. Chuyển nền rồi quay lại cho tiếp tục từ trạm hoặc đầu bài đã trả phí. Chủ động bỏ bài sau khi đã bắt đầu thì kết thúc mã lượt, không thưởng. Nếu lỗi tải khiến không chơi được thì hoàn phí một lần. Không phát mệt giữa cú đang bay.
3. **Hoàn thành** nhận 4 điểm môn chính, 1 điểm bổ trợ, 5 Drops và 1 tinh thạch. Bài gốc chốt bằng một động tác bổ trợ khoảng 5 giây, mặc định luyện môn yếu nhất trong ba môn còn lại. Cho chọn khác trước khi làm. Nếu bằng nhau, ưu tiên thứ tự Mạnh, Linh hoạt, Sáng tạo, Bền. Ví dụ sau khi chui hộp, nén người đẩy cửa mềm hoặc in hình lên bảng. Động tác này luôn hoàn thành được, có trợ giúp, không lấy lại phần thắng. Bài phối hợp cho điểm phụ đúng môn đã công bố.
4. **Nhận thưởng** một lần với mã lượt, kể cả khi đóng app ở động tác cuối. Bài đã thắng vẫn được chơi kiếm điểm ở lượt mới. Không dùng khoá trả thưởng một lần theo mã level cũ. Khi đủ điều kiện, về Home có thể lột xác, không tự biến hình.
5. Ba lượt đầu làm mẫu với mục tiêu lớn. Sau hai lần hụt cùng thao tác, cho xem cử chỉ mẫu, bài S1 có quỹ đạo. Không tự chơi hộ. Bỏ đếm ngược trong các bài học, không xếp hạng bắt buộc.

**Vì sao có điểm phụ?** Nếu chỉ thích bật nhảy, người chơi vẫn tự làm được các bài tập nhỏ để học thêm cách nén, uốn và giữ nhịp. 80% điểm có thể tiếp tục thuộc Linh hoạt. Chơi đa dạng được nhiều cách thể hiện hơn. Không bắt mọi bé tập đều để qua cửa.

## 4. Tiến hoá và kinh tế

Mỗi bậc cần đủ trạng thái, cấp chăm, tổng điểm tập, sàn từng môn và chi phí. Lần đầu chỉ cần hai lượt thành công, từ lần thứ hai cần ít nhất bốn lượt **mới** sau khi lột xác. Điều này tránh người tích dư từ lâu bỏ qua hẳn một giai đoạn sống. Không giới hạn chỉ số tập theo bậc. Lột xác chỉ tiêu Drops và tinh thạch.

| Kỳ | Lv | XP tổng | Sàn mỗi môn | Tổng bốn môn | Drops / tinh thạch riêng kỳ | Ngày tham chiếu* | Thay đổi phải nhận ra sau khi chốt |
|---|---:|---:|---:|---:|---:|---:|---|
| E0 | 1 | 0 | 0 | 0 | 0 / 0 | 1 | Giọt mực, mặt, râu và dấu má |
| E1 | 3 | 30 | 0 | 10 | 6 / 2 | 1 | Có phần cơ thể đầu tiên biết đón bóng |
| E2 | 6 | 150 | 2 | 50 | 24 / 8 | 3 | Đổi dáng nghỉ và cách di chuyển, nhận ra từ xa |
| E3 | 11 | 350 | 6 | 125 | 45 / 15 | 7 | Lộ hình quái vật rõ, tiếng chào riêng |
| E4 | 17 | 590 | 11 | 225 | 60 / 20 | 12 | Hai bộ phận phối hợp, tạo cách dùng đồ mới |
| E5 | 25 | 910 | 17 | 350 | 75 / 25 | 18 | Một nét cũ biến thành cơ quan mới, hiện vân dưới da |
| E6 | 34 | 1.270 | 25 | 500 | 90 / 30 | 25 | Khung thân tái cấu trúc, nét sơ sinh quay lại dưới dạng lớn |
| E7 | 44 | 1.670 | 35 | 700 | 120 / 40 | 35 | Tua hoặc vây phân nhánh, biết phối hợp theo nhịp chơi |
| E8 | 56 | 2.150 | 46 | 930 | 138 / 46 | 47 | Dáng thu gọn và dáng phô diễn, chuyển trạng thái theo đồ chơi |
| E9 | 70 | 2.710 | 60 | 1.200 | 162 / 54 | 60 | Thân trưởng thành, một màn biểu diễn từ ba ký ức của chính nó |

*Ngày trong kịch bản 2 phiên × 2 lượt thắng mỗi ngày, dùng táo và nắng, nhận đủ thưởng. Đây là lịch mô phỏng. Nếu cứ bốn lượt tính phí mới hoàn thành ba, E9 ở ngày 80. Kiểm tra mốc 10 phút cần người mới chơi thật. Xem [điều kiện và độ nhạy](pet-life/CHECKS.md).*

**Ví tiền.** Mỗi lần thắng, để dành 3 trong 5 Drops cho kỳ kế tiếp cho tới khi đủ. Hai Drops còn lại dành mua đồ. Phần để dành vẫn nằm trong tổng tiền và có thể chủ động dùng sau khi biết sẽ thiếu bao nhiêu. Tinh thạch chỉ dùng tiến hoá, kiếm qua luyện tập, không bán theo mức hiếm. Theo đường chuẩn 240 lượt thắng thu 1.200 Drops và 240 tinh thạch, chi 720 Drops và 240 tinh thạch. Còn 480 Drops cho sở thích nếu chưa mua gì. Làm đồ và phòng đẹp là chỗ tiêu sau E9, chưa định giá tiền thật.

**Giữ bí mật.** Bảng chỉ báo ví dụ “Level 6 ✓ · Care 4/4 ✓ · Training 45/50 · New wins ✓ · Crystals 7/8 · Drops 24/24”. Mở chi tiết mới thấy chỉ số nào dưới sàn. Nền luôn là chính COghe hiện tại. Khi đủ, nhấn giữ “Evolve” có xác nhận chi phí và lưu ý hình thể được giữ tới kỳ sau. Có thể quay ra. Không có thử dáng, gợi ý hình qua tên, bóng, màu viền, phần thưởng trong album trống hay câu chữ “tập thêm để mọc…”. Chỉ sau biến đổi mới giải thích hai ký ức đã góp phần tạo kết quả.

**Sau E9.** Chủ vẫn chơi, nuôi, tích điểm không trần gameplay, mở biểu diễn với đồ mới và sưu tập các khoảnh khắc. Không tự trở về E0 để chơi lại. Không tiếp tục để dành tiền cho mốc chưa công bố. Tạm dừng cấp tinh thạch khi hết công dụng, công bố rõ ở sảnh. Lần cập nhật thêm kỳ mới dùng dữ liệu đã lưu và yêu cầu có lượt mới sau khi mở kỳ. Không tính lại ngoại hình cũ.

## 5. Việc cần chứng minh trước khi làm đủ chín kỳ

**Bản thử đầu** có một đường đi liên tục từ nở đến E1, đủ bốn thanh, táo và một món trả phí, ba bước tắm, ngủ thường, sân nắng, bóng, bốn môn cơ bản, lưu và khôi phục, một album xem tại máy. Có bốn hướng cơ thể, một cách ghép chung đủ sáu cặp lai từ các chi đã làm, và một trường hợp cân bằng. Chưa bán đồ thật, chưa gọi quảng cáo thật, chưa xuất ảnh công khai. Thử nhiều mốc bằng đồng hồ và hồ sơ QA riêng.

**Bản thử thứ hai** thêm bậc E2–E3, động tác riêng từng cặp lai, trống và kèn, kiểm chứng S5/S6/S13, hai phiên phục hồi, thử thiết bị yếu và trải nghiệm thật nhiều ngày. Chỉ mở rộng E4–E9 khi người chơi nhận lại đúng bé và thích quay lại vì muốn tương tác. [Bàn giao kỹ thuật, các tiêu chí thử và số liệu](pet-life/CHECKS.md) ghi rõ bằng chứng cần có.

**Câu hỏi khi xem buổi thử.** Nếu giấu các con số, người chơi có đọc được COghe đang cần gì? Sau khi lớn, họ có tự tìm món đồ muốn thử lại? Khi đưa ảnh cho bạn, họ nói về màu mũ hay kể một chuyện hai đứa đã cùng làm? Câu trả lời quyết định đợt tiếp theo ưu tiên thêm đồ, thêm trò hay làm lại dáng.
