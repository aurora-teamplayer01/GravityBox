# COghe · Từ phòng kính đến cuộc trốn thoát lớn

**[Magnet Lab · Campaign C31–40](../../Docs/LevelDesign/COghe/PetMagnet/README.md)** · [Ảnh trong game](../../Docs/Verification/PetMagnet/review.html) · [Kiểm chứng](../../Docs/Verification/PetMagnet/README.md). Mười phòng mới dùng lực hút và đẩy theo vị trí từng hạt. Ba phòng có hai đường in dấu. Bốn phòng có nước dâng, dòng ngược và cá tuần tra.

**[Thiết kế Campaign C21–30 · Kho hình dạng](../../Docs/LevelDesign/COghe/PetFoundry/README.md)** · [Duyệt từng phòng](../../Docs/LevelDesign/COghe/PetFoundry/review.html) · [Booster miễn phí từ C03](../../Docs/LevelDesign/COghe/PetFoundry/EARLY.md) · [XP tăng theo phòng, chơi lại nhận ⅓](../../Docs/LevelDesign/COghe/PetFoundry/BALANCE.md). Đã có trong Pet Life. [Bản chơi và kiểm thử](../../Docs/Verification/COghePetLife/Foundry/README.md) · [Cơ quan trong Unity](../../Docs/LevelDesign/COghe/PetFoundry/MECHANISMS.md).

**Kế hoạch C11–C40 · Pet Life · 18/12/2026**

[Luật bản đang chơi](../COGHE_PET_LIFE_GDD.md) · [Tài liệu thử Campaign và Train](../../Docs/Verification/COghePetLife/Campaign/README.md) · [Hồ sơ Linh hoạt](../../Studies/PetLife/Assets/Training/Agility.md)

**Điều chỉnh ngày 21/12/2026.** C11–20 dùng phòng vượt khung nhìn, camera theo 32 hạt và 15–24 chốt. Mặt nước cản chuyển động, thay đổi gia tốc và đẩy phao cuối. Xem [phép thử, số lần bật và tuyến từng phòng](../../Docs/Verification/COghePetLife/Tide/README.md). Phần dưới lưu lại kế hoạch ban đầu.

**Cập nhật 19/12/2026.** Bản macOS đã có C01–C20. Xem [ảnh và kết quả](../../Docs/Verification/COghePetLife/FloodLab/README.md) cùng [hồ sơ thực tế từng phòng](../../Docs/LevelDesign/COghe/PetFlood) để đối chiếu với ý tưởng bên dưới. C21–C30 còn ở bước thiết kế. Thời gian và tỷ lệ thắng là mục tiêu thiết kế. Chỉ công nhận một phòng hoàn thành khi có bản chạy, lời giải và thử phục hồi.

## Luật điều khiển xuyên suốt

**C01–C10 và tất cả phòng mới dùng chung điều khiển Slime.** Khi COghe đang bám, đặt một ngón vào vùng chơi, kéo ngược hướng muốn bật rồi thả. Kéo càng xa thì lực càng lớn. COghe bật theo hướng ngược với ngón tay. Camera đứng yên lúc ngắm và theo bé sau khi thả. Chỉ ngắm cú tiếp theo khi bé bám lại. C08 Twin Spires, C09 Cargo Climb và C10 Reactor Run dùng quy tắc đó ngay cả khi leo cao hoặc đẩy thùng.

Chỉ thay đổi hình học phòng và cơ quan tự hoạt động. Bé đáp xuống đĩa để gọi toa, tì vào van để đổi dòng, bật vào thùng để đẩy, chạm khuôn bằng thân để biến hình. Ngoài thao tác kéo ngược rồi thả, người chơi không cần chạm cơ quan, điều khiển giữa đường bay, bấm theo hiệu lệnh, kéo thanh ngang hoặc đổi chế độ. Những trò có cách điều khiển riêng thuộc **Train**.

## 1. Vòng chơi

**Chăm để đủ sức → tập để có thêm lựa chọn → vượt Campaign để lớn lên → tiến hoá và đem hình thái mới trở lại phòng kính.**

- Mỗi khi trở về nhà, hiện ảnh cửa tiếp theo và đúng một việc có thể làm ngay. Ví dụ nếu thiếu 5 điểm tập, chạm vào mở trang tập và nêu rõ tập môn bất kỳ cũng đủ. Khi quay lại, giữ phòng đang chọn.
- Một buổi 3–6 phút có thể gồm một phòng mới, một trò ngắn người chơi thích và một lần chăm. Không chèn lịch ngủ bắt buộc giữa hai nửa của cùng một câu đố.
- Campaign chỉ trao XP. Điểm bốn môn, Drops và tinh thạch tiếp tục đến từ luyện tập và phần quà mở đầu. Không dùng phần thưởng phòng để chọn hộ nhánh tiến hoá.
- Mỗi cụm năm phòng giới thiệu một cơ quan ở vị trí an toàn, đổi hoàn cảnh, cho phối hợp, cho chọn đường và kết thúc bằng một màn biểu diễn. Sau boss hạ áp lực căn thời gian, giữ số quyết định có ý nghĩa.
- Gợi ý dùng chuyển động thật. Một bong bóng trôi lên để lộ dòng nước, một giọt đọng rồi trượt khỏi dải yếu, ổ khoá nháy cùng biểu tượng với khuôn. Sau hai lần trượt cùng chỗ mới gợi ý điểm tiếp theo.

## 2. Dùng bốn chỉ số mà vẫn giữ đường giải chuẩn

| Môn | Hành vi dự kiến | Giới hạn cho bản mẫu | Kiểm tra quyết định |
|---|---|---|---|
| Linh hoạt | Kéo tới vạch 100% như hiện tại. Kéo thêm có quỹ đạo dài hơn | Giữ mức của C04–C10. Từ 2 tới 26 điểm, tốc độ tăng thêm tối đa 0–5% khi kéo vượt vạch | Cùng cú kéo 0–100% phải đáp như cũ. Vẽ đúng vận tốc nhả. Thử cả sát mép và thả ngoài khung |
| Sức mạnh | Dải nâng có vân hổ phách giữ được lâu hơn trước khi trượt | Thử 2,8–4,2 giây. Dải có ba nấc báo sắp trượt. Kính thường bám vô hạn. Phủ trơn tím luôn làm rơi | Từ dải yếu luôn có bệ nghỉ ở tầm lực cơ bản, đủ ít nhất 0,8 giây dư sau một cú căn thông thường |
| Sức bền | Tích luỹ áp lực dưới nước hoặc nhiệt trong luồng nóng. Vào túi khí hoặc hốc mát để hồi | Thử 5–7 giây liên tục. Bản đồ chỉ đo một loại nguy cơ tại một thời điểm. Cạn thanh đưa về hốc an toàn gần nhất | Lời giải gốc dùng dưới 75% sức chịu tối thiểu mỗi đoạn. Kháng cao mở đường tắt, không cho xuyên tường |
| Sáng tạo | Khi đáp lên khuôn, COghe tự nắn thành chìa, phao hoặc nêm tạm thời | Một khuôn dạy miễn phí, khớp rãnh theo biểu tượng. Chỉ số cao mở khuôn phụ có đường tắt, không sao chép vĩnh viễn | Có tuyến cơ bản không cần chuyên Sáng tạo. Hết tác dụng phục hồi nguyên hình và collider chuẩn trên bệ an toàn |

Giới hạn áp dụng cho lợi thế trong phòng. Chỉ số tích luỹ vẫn tăng. Dùng cùng bộ va chạm và khối lượng cho E0–E9. Dáng thật hiện lúc nghỉ, thân lỏng khi nhảy hoặc chui khe. Mắt, sừng và xúc tu không được che đích, tạo lực hoặc mắc cửa.

## 3. Hai chương, hai khoảnh khắc đáng nhớ

**C11–20 · Bể thí nghiệm bị ngập.** Khi người chơi đã quen tìm lối ra phía trên, nước dâng khiến bệ quen thuộc biến thành chiếc bè. Ở boss, chủ động nhấn chìm căn phòng lại là chìa khoá để mở lối ra.

**C21–30 · Kho hình dạng.** Ban đầu COghe phải tìm chìa. Sau đó người chơi nhận ra chính COghe có thể trở thành chìa. C30 cho hai lối về đích đủ khác nhau để người chơi khoe cách mình giải.

Độ khó tăng theo số lần phải chọn điểm bám, góc bật và lực để kết hợp cơ quan. Mỗi cú kéo ngược rồi thả tính một quyết định. Một cú có thể đổi ray, nhận hình ở khuôn và bật nảy qua nhiều bệ. Chờ bệ hoặc chờ cơ quan phản ứng không tính thêm. Ghi số cú tham khảo sau khi có đường giải thực tế, chấp nhận đường tắt thông minh.

| Mã · tên | Bố trí và cách qua ở mức tối thiểu | Thử thách mới hoặc đường tắt | Điểm về khi trượt |
|---|---|---|---|
| C11 · Chỗ bám cuối | Bật từ đáy trái tới dải vàng, sang gờ kính phải, đáp lên nút rồi bật vào cửa | Học dải tụt ba nấc. Máng hứng trả thẳng về bệ xuất phát | máng |
| C12 · Đổi tay | Đáp lên nút thấp trái để hạ dải phải. Đổi vách, bật lên bệ có chốt rồi ra cửa | Dải thứ hai đổi phía. Sức mạnh cao cho phép chờ chuyến bệ tiếp theo | gờ giữa |
| C13 · Cần trục | Bám vào đối trọng cho sức nặng của bé kéo bệ đối diện lên. Bật sang bệ, đáp lên công tắc | Ròng rọc truyền chuyển động trực tiếp, có đường mạch tới chốt | dưới cần |
| C14 · Vượt toa | Đáp vào đĩa gọi toa, bám dải khi toa lọt dưới vách, bật sang toa bên kia rồi vượt hai bậc tới cửa | Kéo dài có thể cắt một đoạn. Giữ nguyên đường qua hai toa | trạm toa |
| C15 · Đảo chiều | Bám đối trọng trái, đi toa, bật lên nút đảo ray phía trên rồi dùng chính toa đó trở về cửa | Chốt đã mở giữ nguyên. Mục tiêu cũ trở thành phương tiện quay lại | trạm đảo |
| C16 · Bọt thở | Bật xuống van đáy để dòng bọt nâng bé vào túi khí, đáp lên bè rồi sang cửa phải | Dạy thanh khí và hốc thở. Có cửa quan sát nhìn thấy đường đi từ đầu | mặt bể |
| C17 · Lặn vòng | Bật theo các gờ chữ U, nghỉ ở túi khí, lao vào van ngược dòng, theo bọt lên bệ rồi sang cửa | Nhánh sâu rút một lần ghé thở. Đầu ống đánh dấu hướng nước | túi khí |
| C18 · Phao hàng | Đáp lên chốt nhả neo bên trái, theo phao lên, bật tới đĩa bên kia để gọi phao về | Khối nổi thay cho thang máy. Đĩa ở hai bờ đều gọi phao về khi bé đáp lên | bờ cuối |
| C19 · Xi phông | Bám dải để hạ van, theo nước sang bể hai, nghỉ giữa rồi bật vào hộp đẩy nó tới cửa hút | Nước chỉ chảy khi van mở. Đáp lên đĩa ở hốc giữa để đưa hộp trở lại ray | hốc giữa |
| C20 · Boss Thủy triều | Bật vào van đáy → đáp lên hai phao để chúng tự khoá cùng độ cao → đi toa gài chốt → đáp vào van cuối để nước nâng bè tới cửa mái | Ba pha. Bệ nghỉ khóa kết quả từng pha. Trước van cuối cho thấy rõ phao nằm dưới lỗ thoát | sau mỗi pha |
| C21 · Bé là chìa | Bật tới gờ kính, đáp vào khuôn tự in hình chìa, bật vào ổ rồi ra cửa | Khuôn đầu tiên miễn phí. Sai góc tự nắn trong vùng ổ. Có đĩa áp lực dự phòng | khuôn |
| C22 · Cánh cửa nặng | Bật vào đĩa mở cửa, đáp lên khuôn nêm rồi lao vào rãnh. Chốt khoá cửa ở tư thế mở và bé tự trở lại hình cũ | Hiểu mô phỏng vật tạm thời. Đường phụ dùng lực bật đẩy hộp dưới ray | chân cửa |
| C23 · Chìa chìm | Đáp lên khuôn trên bờ, bật xuống ổ dưới đáy, ghé hốc khí rồi lao vào phao để đẩy nó qua khoang | Phải nhớ thứ tự. Khuôn phụ biến thành phao, bỏ qua đoạn đẩy | hốc khí |
| C24 · Hai bản in | Bật lên khuôn tròn mở khoang thấp, qua khuôn nêm giữ bệ rồi đáp vào khuôn chìa ở đích | Chỉ giữ một dấu. Máy in cạnh bệ cho lấy lại khuôn, không phải chơi lại | bàn in |
| C25 · Ổ khoá sống | Bật đẩy vật vào ròng rọc, bám dải để hạ khuôn, đáp vào khuôn, luồn hai khe, mở cửa rồi theo phao về đích | Chọn đường biến hình hoặc giải bằng đối trọng. Hai tuyến phải cùng mở chốt cuối | tầng giữa |
| C26 · Luồng ấm | Quan sát đèn báo, bật xuyên quạt nóng lúc nghỉ, đáp vào đĩa khoá quạt từ hốc mát rồi qua cửa | Nhiệt dùng lại thanh sức bền với biểu tượng riêng. Chờ trên kính luôn an toàn | hốc mát |
| C27 · Màn hơi | Đáp lên van dưới, theo hơi nâng lên dải, bật tới van trên rồi sang cửa khi hơi tắt | Một luồng vừa cản vừa nâng. Có mũi tên dự báo trước khi bật | bệ van |
| C28 · Dây chuyền | Đáp lên khuôn nêm, bật vào rãnh chặn toa, sang bệ giữa in chìa, vòng qua hốc mát, đón toa cuối tới cửa | Đổi khuôn trong đường di chuyển. Bật xa đáp trực tiếp được bệ in | bàn in |
| C29 · Tách dòng | Bật tới van chia nước, dùng phao nâng hộp, sang vùng khô rồi bật đẩy hộp bịt hơi, nhảy qua khe | Một hộp được dùng hai lần. Dòng nước và nhiệt ở hai khoang riêng | cửa ngăn |
| C30 · Boss Vượt phòng cách ly | Bám đối trọng cấp nguồn → bật theo đường bể sâu hoặc đường máy in → hội tụ tại trục hơi → đáp lên chốt mở mái rồi bật qua lỗ lấy kẹo | Bốn pha, không đưa luật mới. Đường dài an toàn và đường tắt đều cho cùng XP. Kết bằng hoạt cảnh bé khoe dáng vừa lớn | sau mỗi pha |

## 4. Mở khoá và kinh tế dự kiến

- Sau C10 luôn giữ một thử thách đã mở cho XP và đường ôn cơ bản. Không để một màn mới quá khó hoặc thiếu điều kiện chặn cả vòng lớn lên. Giữ lần lượt C01–C10 đã lưu, rank cũ và tiến độ E1–E9.
- Dự kiến C11–15 từ E2, C16–20 từ E3, C21–25 từ E4, C26–30 từ E5. Chỉ bật cửa chương khi đã vượt boss trước. Cân nhắc từng chương theo ngày chơi thật, không đặt cả điều kiện ngày lẫn level lần thứ hai trên cùng cửa.
- Khởi điểm thử +20 XP cho mỗi phòng mới. Boss cũng chỉ XP. Cho đoạn kết riêng, không thêm tiền, mảnh hay điểm chỉ số. Nếu cộng thẳng cả 20 phòng vào vòng cũ sẽ tạo tới 400 XP bổ sung. Thay vị trí một số lượt ôn bằng lần thắng mới, không thanh toán hai lần cho một lượt.
- Mô phỏng lại lịch 2, 4, 8 lượt/ngày, chuyên một môn, bỏ lượt, vắng ba ngày và mua đồ chơi. Theo dõi ngày đạt E3, E6, E9, tỷ trọng XP theo nguồn và số lần thấy khóa. Mục tiêu E1 trước 5 phút, E2 trước 10 phút với người đã hiểu cách chơi, E9 khoảng 60–90 ngày ở nhịp đều. Không ép người chơi phải đợi đến ngày thật nếu đã đạt điều kiện.
- Kết quả sai kỳ vọng xử lý theo nguyên nhân. Trượt cùng vị trí nhiều lần thì nới bệ hoặc sửa tín hiệu. Đủ XP nhưng thiếu tài nguyên thì hiển thị trò tập có thưởng. Không dùng tăng tiền để che lỗi quỹ đạo.

## 5. Kỹ thuật và kiểm chứng

1. **Bản đồ.** Cấu trúc hiện có 10 vị trí Campaign dùng chung chỉ số lưu cũ với luyện tập. Không tăng mỗi hằng số độ dài. Trước C11 chuyển sang danh mục ID cố định, lưu tiến độ và hạng riêng theo ID, chia trang 10 phòng, giải pháp dự phòng cho phòng bị ẩn. Duy trì ánh xạ C01–C10, lượt dở, sao, tiền đã trừ, vòng ôn và hai slot lưu. Không đổi ID ở các môn khác. Thử nâng cấp v9, v10 và khi một bản lưu hỏng.
2. **Cơ quan.** Dùng vùng vật lý có hình ảnh đồng bộ. Thanh chịu đựng nhận nguy cơ nước hoặc nhiệt, trả về tín hiệu cho UI. Thân tự đổi trạng thái khi tì vào khuôn, kiểm tra vùng trống trước khi phục hồi. Mọi cảm biến chỉ đọc va chạm hoặc trạng thái vật lý. Cơ quan không nhận đầu vào cảm ứng riêng. Chốt một chiều, bệ gọi lại và điểm hồi lưu được. Không tính thời gian khi pause hoặc app vào nền.
3. **Dựng từng đợt.** Dựng xám C11, C16, C21 và C26 để thử riêng từng luật. Chỉ sau khi người chơi hiểu được nguyên nhân trượt hoặc biến đổi mới ráp C11–15, C16–20, C21–25, C26–30. Làm boss sau cùng từng cụm. Mỗi phòng có [hồ sơ mười mục](../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md) kèm phác thảo, góc máy, lời giải, vùng va chạm, đường hồi và bản chụp thực tế theo [luật thiết kế](../../Docs/COGHE_LEVEL_DESIGN_RULES.md).
4. **Đọc hình.** Camera chính diện theo COghe và nhìn trước một bệ. Kính sạch luôn bám, tất cả chỗ trơn có lớp phủ và collider khớp. Nút và đích cùng màu, kèm hình riêng. Dây in sát mặt đỡ, ray satin nhẹ, không chồng lớp trong suốt. Dùng chung đường ngắm, điều khiển và âm thanh phòng kính.
5. **Tự động.** Thử liền mạch từ C10 sang phòng mới chỉ bằng kéo ngược rồi thả. Mỗi phòng cần một lượt giải lực tối thiểu, một lượt chỉ số cao, thử thao tác sai thứ tự, thả ngoài mép, 30/60 FPS, quay lại sau pause, tắt giữa pha, chơi lại và lang thang tìm đường kẹt. Kiểm tra không lách qua mái, không mất hạt, không nhận XP hai lần hay tăng kỹ năng từ Campaign. Lượt thử lại cùng phòng không trừ năng lượng lần nữa.
6. **Điện thoại.** Đo riêng phòng nhẹ, phòng nặng, từng boss ở E0 và E9 trên Android tầm trung và iPhone. Ghi thời gian khung hình p50/p95/p99, bộ nhớ, cấp phát, số hạt và chi phí trong suốt. Mục tiêu 60 FPS trên máy thử, không có cấp phát đều mỗi khung từ cơ quan mới. Hạ chất lượng hiệu ứng trước khi cân nhắc chỉnh vật lý.
7. **Thử với người chơi.** Mỗi vòng mời 8–12 người chưa xem lời giải, quan sát theo nhóm. Nếu hơn một phần tư không hiểu thao tác đầu sau 20 giây, sửa cách chỉ dẫn. Theo dõi số lần thử đến thắng, tỷ lệ phải dùng gợi ý, lần rời phòng, lựa chọn tuyến và lý do quay lại tập. Chỉ thu số liệu theo lựa chọn riêng tư của bản phát hành. Không gắn đo từ xa vào bản thử này.

**Tiêu chí để mở rộng tiếp.** Người chơi giải thích được vì sao vừa trượt, nhận ra ít nhất một lợi thế nhờ mình chọn môn tập, vẫn có đường giải cho cá thể chuyên môn khác, và nhìn thấy COghe dùng cơ thể theo cách mới sau mỗi cụm.
