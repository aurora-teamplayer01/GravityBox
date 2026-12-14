# Alien Pet · Nuôi một quái vật biết nhớ

**Bản thiết kế 0.1 · 14/12/2026 · nhánh `codex/coghe-pet-evolution` · nền Slime S1–S20 ở `75f5f9f3`**

**Lời hứa với người chơi** — “Đây là con quái vật do chính mình nuôi. Nhìn nó thử đoán xem hai đứa hay chơi gì?”

Mở game là gặp COghe. Nó dùng chính cơ thể để cho biết đang cần gì. Người chơi chăm đúng thì nó lớn, tập cùng nó thì nó thay đổi hình dáng, và nó dùng bộ phận mới để làm một việc cả hai vẫn làm hằng ngày. Thoát hộp là một môn trong sân tập. Đích dài hạn là nuôi một cá thể có lịch sử, ngoại hình và thói quen mà chủ muốn kể cho người khác.

[Thử hình dáng và màu](pet-evolution/lab.html) · [Quy tắc sinh hình và kỹ thuật](pet-evolution/GENOME.md) · [Mô phỏng tiến trình](pet-evolution/RESULTS.md) · [Kế hoạch làm và nghiệm thu](pet-evolution/DELIVERY.md)

![Một COghe sơ sinh và bốn dạng quái vật comic](pet-evolution/comic-monsters.png)

*Định hướng mỹ thuật mới cho nhánh nuôi pet. Hình minh hoạ, bản thử 2D và mô phỏng kinh tế là ba loại bằng chứng khác nhau. Chưa tích hợp vào Unity. Mọi mức điểm, thời gian, giá, KPI dưới đây là giả thuyết để thử.*

## 1. Vì sao người chơi quay lại

**Tình huống đích.** Lần đầu ném bóng, bé nhảy hụt rồi lấy bụng đỡ. Tối hôm sau nó phát hiện hai vây nhỏ, tự quạt một nhịp để đón. Vài tuần sau, người chơi chuyển từ chạy sang giải đố. Vây cũ mọc những đầu cảm giác màu tím. Nó giăng vây thành lưới đón hai bóng, rồi ném trả đúng hướng chủ thường chọn. Album ghép ba khoảnh khắc đó. Người xem có thể hỏi “Làm sao con của bạn có cánh biết bắt bóng?”. Câu trả lời là một ký ức chơi cùng nhau.

| Thứ cần kiểm chứng | Điều quan sát được từ sản phẩm tham khảo | Quyết định riêng cho COghe |
|---|---|---|
| Người mới biết ngay cần làm gì | [Pou trên Google Play](https://play.google.com/store/apps/details?id=me.pou.app&hl=vi) giới thiệu cho ăn, vệ sinh, chơi, mini game kiếm xu, tuỳ biến phòng và ngoại hình | Mỗi phòng một thao tác. COghe tự nặn quả táo, nghiêng người về bồn tắm hoặc lôi chăn ra. Đưa Home lên trước màn chơi |
| Tương tác có đáng làm lại? | [My Talking Tom 2](https://play.google.com/store/apps/details?id=com.outfit7.mytalkingtom2&hl=en) mô tả các phản ứng, dạy kỹ năng để mở hoạt ảnh, chăm và chơi ngoại tuyến | Một món đồ có nhiều cách phản ứng theo cơ thể, cảm xúc và lần chơi trước. Đồ chơi luôn dùng được ở nhà, không ép đạt điểm |
| Tò mò về lần lớn tiếp theo | [Tamagotchi Paradise](https://tamagotchi-official.com/us/series/paradise/) mô tả mọc chân, vây, cánh theo cách nuôi và hơn 50.000 biến thể | Cho thấy dấu hiệu trước kỳ, giữ đặc điểm từ bé và một dấu tích qua mỗi kỳ. Đo khả năng phân biệt bằng bóng đen, không dùng số tổ hợp làm lời hứa marketing |
| Người thích chiến thuật muốn điều khiển kết quả | [Hướng dẫn Digimon của Bandai](https://www.bandai.com/amfile/file/download/file/53/product/1276103/#page=7) tách đói, sức lực và nỗ lực tập | Tách rõ nhu cầu ngắn hạn, cấp chăm sóc và bốn điểm luyện vĩnh viễn. Cho thử hướng luyện trước khi khoá dáng |
| Mini game một tay | [Sensor Tower, bảng tải thế giới tháng 7/2026](https://sensortower.com/blog/top-10-worldwide-mobile-games-by-revenue-and-downloads-in-july-2026) có cả game khối và mũi tên trong top 5 | Thử biến thể xếp hình bằng thân mềm và mở đường theo hướng. Đo tỷ lệ tự chơi lại trước khi mở rộng |

Các nguồn trên mô tả sản phẩm hoặc lượt tải. Chưa có căn cứ suy ra tỷ lệ quay lại của Alien Pet. Lợi thế sẵn có là khối chất lỏng vừa làm nhân vật, vừa làm “tay”, vừa tự nặn thành ngôn ngữ. Một trò thay được COghe bằng viên bi mà trải nghiệm giữ nguyên thì còn thiếu lý do để đưa vào game.

## 2. Nhịp chơi và màn hình

- **10 giây.** COghe nhìn theo tay, áp trán vào kính. Đặt một ngón, nó xoè ra ôm ngón rồi để lại hai đốm mực. Có thể chỉ ghé chào.
- **1–3 phút.** Đọc một nhu cầu, chăm, nhận phản ứng và tiến độ. Khi đã đủ, pet có thể rủ chơi thay vì đòi đủ năm thanh xanh.
- **3–8 phút.** Chọn môn, chơi một vài lượt, về khoe một động tác vừa học. Một thao tác từ kết quả dẫn về đúng nơi phục hồi.
- **Nhiều ngày.** Thấy dáng dự kiến, quyết định luyện tiếp hay hoá ngay. Mỗi lần lớn để lại một trang truyện và một động tác mới. Không ép đăng nhập theo giờ hoặc duy trì chuỗi.

### Lần đầu, mục tiêu thấy một lần biến hình trong khoảng 8–12 phút

| Khoảng mục tiêu | Người chơi làm gì | COghe đáp lại và dữ liệu thay đổi |
|---|---|---|
| 0–30 giây sau lựa chọn riêng tư | Chạm vào giọt lạ rơi trong phòng thí nghiệm. Bỏ qua intro vẫn nở tại Home | Sinh một lần, hai râu lệch và chòm đốm má cố định. Chụp trang E0. Không yêu cầu đặt tên hay đăng nhập |
| 0,5–2 phút | Pet nặn táo. Kéo miếng ăn đầu tiên | Bụng sáng, No 35→85, +10 XP, Lv2. Thấy sân tập nhưng nó đang dính bụi |
| 2–4 phút | Tắm sạch rồi đỡ bóng. Có thể đảo thứ tự | Sạch 45→85 và Vui 45→85, thêm 20 XP, Lv3. Nắng khởi đầu 80 và Pin 85. Có thể đi tập trước khi làm xong cả hai |
| 4–8 phút | Chọn môn bằng hình dự báo. Làm hai lượt bất kỳ, kể cả lặp một môn. Các bài đầu có bản tập chậm | Mỗi lượt đạt +4 chính, +1 phụ, 5 Drops và 1 Lõi Sao. Sau lượt đầu mọc thử một nét ngắn. Sau lượt hai có 10 điểm, 10 Drops, 2 Lõi |
| 8–10 phút | Xem bóng, chọn **Evolve** hoặc **Train more**. Nếu xác nhận, chạm kéo vỏ kén ra | Trả 6 Drops và 2 Lõi. Còn 4 Drops. Tạo E1, dáng mới được lưu trước khi diễn |
| 10–12 phút | Ném lại quả bóng. Xem trang truyện trước và sau | Dùng đặc điểm mới đỡ bóng. Cho xem một gợi ý có thể thử lần sau. Không quảng cáo hay yêu cầu chia sẻ chen ngang |

Mốc thời gian dùng để thiết kế buổi thử. Không có bộ đếm buộc chờ. Nếu thoát giữa chừng, chỉ tiếp tục phần còn thiếu. Hướng dẫn mũi tên fade khi người chơi bắt đầu thao tác, chỉ hiện lại khi do dự. Bỏ qua hoạt cảnh không bỏ mất phần thưởng.

**Điều hướng.** Sau thiết lập tuổi và riêng tư, lần đầu đi qua intro ngắn → nở → Home. Lần sau mở thẳng Home. Trên cùng là cấp và một chỉ báo sắp tiến hoá. Giữa là thú 3D chiếm khoảng nửa chiều cao, xung quanh chừa vùng chạm. Dưới gồm Care, Play, Train, Grow. Chạm chân dung để xem năm nhu cầu. Mỗi lúc chỉ nổi một nhu cầu ưu tiên. Grow có hai trang tương lai và các lần đã lớn. Shop nằm trong ngăn đồ. Cài đặt vẫn có nhạc, âm thanh, riêng tư, trợ năng. Tiếng Anh mặc định, biểu tượng + dáng + âm thanh, vùng chạm tối thiểu 48 px logic. Vuốt trên dụng cụ thuộc dụng cụ đến hết cử chỉ, vuốt nền mới xoay camera. Home có thể ngắm 3D. Sân tập giữ góc nhìn và input của từng trò.

## 3. Chăm sóc là đọc tín hiệu, làm cùng nhau

Năm chỉ số 0–100, càng cao càng tốt. Tính khi mở, khi trở về Home và định kỳ bằng thời gian thực, áp dụng đúng một lần. Không dùng thời gian máy trong lúc đang chơi để thay đổi điều kiện giữa một cú ném.

| Nhu cầu và giảm mỗi giờ | Bối cảnh 3D và tín hiệu | Thao tác, thành công, phản ứng khi đổi dáng |
|---|---|---|
| No −3 | Bếp sinh học màu hổ phách. Bụng reo, tự nặn táo | Kéo thức ăn đến gần. Pet vươn ra bắt. Lần đầu một miếng, về sau có thể bẻ đôi hoặc ném cầu vồng. Hàm núi ngoạm rồi nhả hạt, Mực sao cuộn tua gắp |
| Sạch −1,5 | Buồng rửa kính, bọt trôi, đốm bẩn thật trên da | Quệt xà phòng lên 3 mảng rồi xả, tự tráng khi đã sạch 80%. Giáp gai nhấc mai để cọ, Quỷ lướt giũ nước. Không bắt chạm vào vùng bị khuất |
| Ánh nắng −1,5 | Vườn kính trên nóc trạm, bóng lá và gương mặt trời. Màu mờ dần, pet tự vươn về tia nắng | Xoay gương đưa đốm sáng trùm thân đủ 5 giây cộng dồn. Ra ngoài đốm thì dừng. Trời đêm dùng đèn mô phỏng. Vây mở như pin mặt trời, tua nở như hoa |
| Pin −2 | Khoang ngủ xanh đêm, đèn sao, gối mềm. Ngáp, râu gục | Kéo chăn, vặn tắt đèn, vuốt theo nhịp thở 3 lần. Ngủ ngắn chủ động khoảng 15 giây đưa Pin lên 85. Ngủ dài tự chọn hồi đến 100 trong 2 giờ, rồi giảm bình thường. Không cần chờ để chơi |
| Vui −2 | Phòng khách, thảm đàn hồi và đồ chơi thật. Thu mình, nặn trái tim hoặc món đồ | Chạm ôm, lăn bóng hoặc chơi một đoạn 10–30 giây. Chỉ cần hoàn tất tương tác, không xét thắng. Bé cáu được dỗ miễn phí bằng vuốt chậm trước khi chơi |

**Luật XP.** Mỗi nhu cầu tự mở một lần yêu cầu khi ≤60. Chăm đúng có tác động thực và đưa nó lên ≥75 thì +10 XP một lần, đóng yêu cầu. Buổi chăm cơ bản thành công đưa chỉ số lên ít nhất 85, tối đa 100. Chăm sớm khi chưa thiếu vẫn có phản ứng, không cộng XP. Ghi cả tiến trình nếu một hoạt động chia thành nhiều miếng. Không nhận XP khi chỉ mở phòng, diễn lại, thay màu, đợi mất kết nối hay nhận bù khẩn cấp tự động. Chơi đúng món khi pet muốn vui cũng là chăm đúng. Ưu tiên tình huống nguy cấp → nhu cầu chặn bài người chơi vừa chọn → chỉ số thấp nhất → nhu cầu chờ lâu nhất. Làm sai pet diễn hài rồi chỉ lại. Không trừ tiền cho miếng bị từ chối.

**Chống vòng lặp mắc kẹt.** Luôn có thức ăn cơ bản, bồn nước, nắng giả lập, chăn và ôm miễn phí. Khi bận có thể giữ nút hỗ trợ để pet làm phần còn lại sau lần học đầu. Sau khi vắng lâu cho chăm gộp bằng một chuỗi thao tác ngắn, vẫn cho XP theo từng nhu cầu được giải quyết thực sự. Không mở lần lượt năm popup. Có chế độ gửi trạm chăm hộ, đóng băng suy giảm và XP khi vắng. Nếu đổi giờ lùi thì delta bằng 0, giữ mốc cao nhất đã xử lý. Giới hạn suy giảm tối đa 24 giờ mỗi lần trở lại. Quay lại sau 1, 7, 30 ngày có đường vào chơi ngay cả khi ví bằng 0.

### Cảm xúc có hậu quả nhìn thấy được

| Vui khi chuẩn bị tập | Phản ứng tại Home | Ảnh hưởng có thể dự đoán |
|---|---|---|
| 70–100 | Chủ động chuyền bóng, râu hướng về tay | Gợi nhịp rõ trước lượt, ăn mừng riêng |
| 40–69 | Sẵn sàng | Mức hỗ trợ chuẩn |
| 20–39 | Buồn, quay lưng hoặc lăn đi | Tập khó hơn một chút. Trong bài phản xạ, mất nháy báo trước bổ sung, tín hiệu chính giữ nguyên. Trong Thoát hộp cần chạm gọi trước lượt đầu, vẫn giữ chỉ báo kéo. Có nút dỗ hoặc trợ năng |
| 0–19 | Cáu, hất gối, xô tháp đồ chơi, từ chối vào sân | Dừng trước lúc vào, không mất tài nguyên. Vuốt 5–10 giây hoặc chạm ôm có hỗ trợ đưa Vui lên 45. Chơi thêm một đoạn để hoàn tất yêu cầu. Đồ chơi tự trở lại |

No hoặc Pin dưới 25 chặn vào bài. Sạch hay Nắng dưới 15 thì cần rửa nhanh hoặc sưởi. Phím **Care now** chỉ thẳng nhu cầu thiếu và lưu môn muốn tập. Chốt trạng thái khi bắt đầu. Không đảo hướng, làm trễ, huỷ thao tác đã nhận, thay đổi trọng lực, lực bám, lực ném hoặc phá đồ đã mua. Một lượt thua vẫn được thử lại miễn phí. Không dùng tâm trạng xấu để ép mua.

### Kiệt quệ, chết và trở lại

Đề xuất giữ hậu quả chết trong thế giới game với đường hồi sinh miễn phí. **Không chết khi đóng app.** Nếu No và Pin cùng ≤10, hoặc ba nhu cầu cơ thể ≤10, chuyển kiệt quệ. Nếu trở về sau thời gian dài, gặp kén ngủ, chạm mở để chăm. Chỉ khi đang chơi, bé mới có thể chết nếu người chơi bỏ qua cứu trợ ba lần ở ba lần ghé Home khác nhau, cách nhau tối thiểu 12 giờ mỗi lần, vẫn ở mức nguy kịch. Chỉ ghi bỏ qua khi người chơi chủ động chọn rời đề nghị cứu rồi sang hoạt động khác trong Home, không tính đóng app, gián đoạn, trẻ chạm nhầm hoặc đồng hồ chạy. Thoát nguy cấp xoá bộ đếm. Hiện rõ hậu quả trước lần cuối.

Khi chết, mực tan thành một lõi sao còn chớp nhịp quen. Các hoạt động dừng. Đặt lõi vào bể, làm ấm, cho ăn và chạm theo nhịp để hồi sinh trong 30–60 giây. Cho lựa chọn rút ngắn, không thu phí, không cần mạng, không quảng cáo. Khôi phục đúng cá thể, dáng, điểm, đồ, ký ức và tiến trình. Đặt các nhu cầu ít nhất 75, không phát tiền hoặc XP hồi sinh. Trẻ nhạy cảm có thể dùng chế độ chỉ ngủ kén. Thử hai kịch bản bằng storyboard với phụ huynh trước khi làm hoạt cảnh, dừng phương án gây sợ mất pet.

## 4. Đồ chơi, kỷ niệm và học cách nói chuyện

**Hai cách dùng cùng một vật.** Chơi với bóng ở nhà phục hồi Vui, lưu thói quen và luyện cử chỉ miễn phí. Khi vào sân có luật thắng, mục tiêu, điểm tập và Lõi. Không bắt mua tạ mới cho tập Mạnh. Khi người chơi mới chỉ có một món thì bày đúng một món. Về sau trưng bày 3 món hay dùng, những món còn lại cất trong ngăn, tránh làm kín sàn. Để COghe thỉnh thoảng tự lôi một món ra mời.

| Mốc dự kiến | Đồ chơi và cách chơi đôi tại Home | Kỷ niệm có thể học |
|---|---|---|
| Lv1 | Bóng quà tặng, vuốt cho lăn hoặc búng lên cao | Nhớ thích ném bổng hay lăn sệt, chủ động trả cùng kiểu |
| Lv2 | Gương, vẽ nét trên kính để pet nặn theo | Chào bằng nét tròn, trái tim hay đường sóng được nhận diện tại máy |
| Lv3 | Tạ, hai bên cùng giữ và buông khi tạ đến đỉnh | Thuỳ nâng lệch một bên nếu thích bắt bằng bên đó |
| Lv4 | Trống, gõ nhịp ngắn rồi để pet đáp | Tự gõ lại nhịp quen khi chủ mở phòng |
| Lv6 | Kèn ba phím, nối nốt đèn bằng một đường kéo | Học giai điệu ba nốt, chơi trong lễ tiến hoá |
| Lv8 | **Đèn đom đóm**, di ngón tay để dẫn cả đàn bay vào tua | Tua chớp theo hướng vẽ |
| Lv10 | **Bong bóng đôi**, kéo màng xà phòng rồi giữ trên đầu pet | Thổi bong bóng hình dáng cũ của mình |
| Lv12 | **Sân khấu bóng**, xoay đèn để hai bóng khớp | Tự diễn hình quái vật đang mơ trở thành |
| Lv15 | **Vườn âm thanh**, gảy cọng cây để slime chia nhau hát | Tập một nhịp dành cho lúc ru ngủ |
| Lv18 | **Nam châm mực**, đưa nam châm quanh ống kính để da nổi gai mềm | Nhớ phía nghiêng khi được vuốt, không đổi hình cố định |
| Lv21 | **Đầu bếp tí hon**, cùng nhào bột và nặn một trong ba khuôn | Tặng chủ chiếc bánh mang dấu má của mình |
| Lv28 | **Hồ sao**, kéo mồi sáng để đàn cá bơi qua vây pet | Đàn cá xếp thành chòm sao của đời trước |
| Lv36 | **Sàn diễn quái vật**, chọn nhạc rồi chạm để gầm, xoay, làm mặt ngầu | Chơi lại tổ hợp ba động tác trong thẻ khoe |

Bóng, ôm và hoạt động cơ bản luôn miễn phí. Kèn, trống, bóng bay, con quay, hộp nhạc giữ nguyên ID quà từ Hiểu COghe. Mốc pet mới cho năm bài tặng này lần lượt theo thứ tự trống Lv4, kèn Lv6, bóng bay Lv8, con quay Lv12, hộp nhạc Lv18. Phân biệt bóng bay hiện có với trò xà phòng mới. Đồ mới có thể thử trước, sau đó mua vĩnh viễn bằng Drops ở mốc. Thử giá 8/15/25 cho đồ nhỏ/vừa/lớn, ngoài giá các món cũ. Trò tại Home không phát Lõi. Một món chỉ có thể đáp ứng một yêu cầu Vui đang mở.

**Hiểu COghe thành ngôn ngữ sống.** Từ Lv1 đơn giản là đọc táo, tim, bóng. Sau E1 học chuỗi hai hình. Sau E3 vật + số lượng hoặc nhịp. Sau E5 hai hành động có thứ tự. Sai thì nó nhại lại một cách buồn cười và làm mẫu chậm, không trừ điểm. Trước khi đề nghị đồ chơi mới phải trao hoặc cho mượn ngay trong bài. Không hỏi vật người chơi không có. Hiểu COghe mở quan hệ và trò mới, không chặn đường đến bốn môn cơ bản.

**Ký ức nhỏ.** Lưu tối đa 3 thói quen hiện hành, ví dụ bên bắt bóng, tiết tấu, kiểu vuốt. Chỉ tính các lần vui chơi riêng biệt, không đếm từng frame. Ba trong năm lần gần nhất cùng một hành vi thì phản chiếu lại ở cơ hội thích hợp. Có thể học lại. Khi tiến hoá, chọn một kỷ niệm nổi bật của kỳ làm hoạt cảnh ra mắt. Không lưu giọng nói, đường vuốt thô hay hình vẽ tự do.

## 5. Sân tập

### Bốn môn đầu, bốn cảm giác tay khác nhau

Mọi môn có bài nhập môn Lv2, chơi được ngay sau lần cho ăn đầu. Hiện hai gợi ý và lối mở cả bốn, không yêu cầu đọc bảng chỉ số. Tên dưới đây là tên làm việc. Môn chính +4 và phụ +1 khi đạt chuẩn. Lượt tự do ở nhà không có điểm tập.

| Môn | Cách điều khiển, mục tiêu đầu | Tăng độ khó và sửa sai | Điểm |
|---|---|---|---|
| **Đẩy lõi** | Giữ cho COghe dồn mình vào một phía rồi nhả để đẩy 3 thùng mềm tới vạch. Mỗi thùng ở sẵn trên ray, có vạch lực to | Một vùng đạt lớn → vật nhẹ và nặng → hai nhịp liên tục → chọn thứ tự. Thiếu lực được đẩy tiếp. Không cần bấm liên tục | Mạnh + Bền |
| **Săn đom đóm** | Chạm trái hoặc phải để vươn vây đón 5/8 đốm. Hình dạng và hướng bay báo trước, không chỉ màu | Chậm → đổi bên → mồi giả rõ nét → chuỗi theo nhịp. Trượt 3 lần thì có bản chậm. Tay trái/phải đổi được | Nhanh + Mạnh |
| **Lặn trong mây** | Giữ để phồng và nổi, thả để hạ. Đưa thân xuyên 4/6 vòng không làm vỡ bọt mực | Vòng rộng → lên xuống → dòng khí ngang → chọn đường dài an toàn. Hồi tại phao, không cần nghiêng máy hay thổi micro | Bền + Trí |
| **Thoát hộp** | Kéo rồi thả như Slime S1. Toàn bộ 32 hạt qua cửa mới thắng. Mục tiêu là đọc đường và sử dụng cơ quan | S1–S20 dùng nguyên cảnh và logic. Có Retry, giữ cú kéo khi ra ngoài vùng chọn. Không giới hạn thời gian. Boss S10 và S20 không chỉ lời giải | Trí + Nhanh |

Kiểm tra đủ 16 cách chọn hai lượt đầu theo thứ tự cho thấy có thể bắt đầu với 4 hệ đơn hoặc 6 hệ lai. Hệ cân bằng cần thêm lượt. Ví dụ, nếu chưa chốt E1, chơi một lượt mỗi môn sẽ được [5,5,5,5] và ra Quỷ nhật thực. Không cần ép đủ bốn môn ngay lần đầu.

Ba môn mới có vòng ngắn mục tiêu 25–60 giây. Thoát hộp có thể dài hơn. Với lượt thắng Thoát hộp cho cùng gói nền và huy hiệu riêng, ưu tiên kiểm tra phần thưởng mỗi phút trước khi nhân hệ số. Thua không mất điểm, không trừ vật phẩm hoặc nhu cầu, Retry ngay. Sau hai lần hụt cùng một động tác, gợi tập chậm hoặc đổi bài. Giữ gói nền khi đạt chuẩn bằng hỗ trợ. Huy hiệu ghi kỹ năng, không cộng thêm chỉ số làm sai hướng người chơi chọn.

### Bậc luyện gắn với cấp chăm sóc

| Bắt đầu ở Lv | Đẩy, săn, lặn | Thoát hộp | Mục tiêu |
|---|---|---|---|
| 2 | Bài đầu, có làm mẫu | S1–S3 | Tự làm được động tác và thấy cơ thể phản ứng |
| 4 | Luyện lại trong bố cục khác | S4–S6 | Thấy quan hệ giữa nhịp, độ nén và kết quả |
| 6 | Thêm biến thể có lựa chọn | S7–S9 | Quyết định hướng luyện đầu tiên |
| 8 | Thử thách chương một | S10 | Boss thưởng góc trưng bày tại Home, không chặn tiến hoá |
| 10 | Bài mới để nghỉ nhịp | S11–S13 | Áp dụng một kỹ năng trong ngữ cảnh mới |
| 13 | Phối hợp có thứ tự | S14–S16 | Tự chọn cách giải |
| 16 | Chuỗi dài, có phục hồi | S17–S19 | Đặt kế hoạch |
| 20 | Thử thách chương hai | S20 | Thưởng hoạt cảnh khoe hai thời kỳ và bệ cúp đặc biệt |

Trong từng môn, bài mới cần cấp và hoàn thành bài trước. Bài cũ đã mở luôn luyện lại được khi đủ sức, kể cả sau migrate. Thiếu Lv thì nút chỉ đúng một việc chăm còn thiếu. Không yêu cầu thắng liên môn. Quyền tập cơ bản không cần sở hữu đồ tại Home hay tiến hoá. Nếu mắc S5, vẫn tập Trí qua bài bổ trợ hoặc trò khác. Khi bổ sung level cụ thể dùng [mẫu màn](../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md) và [quy trình hiện có](../Docs/COGHE_LEVEL_DESIGN_RULES.md).

**Bài bổ trợ sau E1.** Trước khi tập, cho chọn nhận +1 mặc định hoặc ghép một bài 5–10 giây cho hệ yếu. Mạnh nén một bọt, Nhanh bắt đom đóm, Bền giữ nổi qua một vòng, Trí ghép hai mảnh. Nếu bỏ qua hoặc hụt, giữ điểm phụ mặc định. Không cộng hai lần. Khi chỉ số còn thiếu chặn tiến hoá, đề xuất một lượt chính +4 hoặc bốn lượt phụ +1. Chỉ đưa số lượt cho điều kiện đang xét, không hứa đủ nếu các điều kiện khác còn thiếu.

### Kho trò mở rộng khi bốn môn ổn

| Môn | Điều riêng của slime | Điểm chính và phụ |
|---|---|---|
| Lấp ô sống | Chọn chỗ thả để COghe tự trải thành miếng lấp bảng nhỏ, có một lần co lại | Trí, Mạnh |
| Hẻm mũi tên | Chạm ống theo thứ tự để kéo từng tua về thân mà không vướng nhau | Trí, Bền |
| Trống hai bóng | Chạm theo tiếng gọi và bóng nảy, mỗi vây là một mặt trống | Nhanh, Trí |
| Chuyền sao | Quét vòng để quấn bóng, nhả cho tua gửi tới cọc kế | Nhanh, Bền |
| Đắp đập | Chia lượng gel hình ảnh để giữ 3 chỗ rò theo áp lực, đổi bên bằng vuốt | Mạnh, Trí |
| Kéo tàu | Giữ rồi kéo từng nhịp đồng bộ với tua, chở viên lõi về đích | Mạnh, Nhanh |
| Vượt thuỷ triều | Nén thân dưới sóng rồi thả ở mặt nước để hít thở | Bền, Mạnh |
| Dòng sao | Dẫn đàn hạt qua cổng rộng, giữ chuỗi đuôi đủ dài đến cuối | Bền, Nhanh |

Chỉ thêm trò sau khi đo xem người chơi có tự chọn chơi lại. Trước mỗi trò có một món đồ hay cử chỉ tại nhà cho thử. Mỗi tuần thử một bố cục thay đổi dùng hạt giống chung, không độc quyền phần thưởng hết hạn. Mini game dùng bộ quy tắc riêng nếu cần chia hình, không sửa luật tách hoặc thắng của Thoát hộp.

## 6. Cấp, tài nguyên và nhịp tăng trưởng

**Ba trục riêng.** XP chăm quyết định Lv và quyền vào bài. Bốn chỉ số Mạnh, Nhanh, Bền, Trí tăng cộng dồn, không mất khi tiến hoá và không đặt trần thiết kế. E là số lần biến hình đã xác nhận. Một bé Lv20 có thể chủ động ở E2. Không tự tiến hoá khi chưa chọn. Trong sân tập không bán lực ném, độ bám hay lợi thế giải màn.

- Lv1 ở 0 XP, Lv2 ở 10, từ Lv3 cần tổng `30 × (Lv − 2)` XP. Mỗi lần giải quyết đúng một yêu cầu được 10 XP.
- Mỗi lượt hoàn thành đạt chuẩn, gồm chơi lại, trả 5 Drops + 1 Lõi Sao + 4 điểm chính + 1 điểm phụ. Trừ 5 No, 3 Sạch và 7 Pin một lần tại quyết toán. Không có phí vào cửa. Tính theo mã lượt để không cộng hai lần khi trở về từ Pause hay khi ứng dụng bị đóng.
- Drops là tiền mềm sẵn có. **Lõi Sao** là vật liệu riêng chỉ từ luyện tập, dùng ở mọi hệ và luôn rơi khi đạt. Không có xác suất, quảng cáo hoặc tiền thật để đổi hình đã khoá. Trong thử nghiệm, cất riêng 3/5 Drops mỗi lượt cho kỳ gần nhất tới khi đủ giá. Ví vẫn hiển thị tổng, phần để dành và phần mua được. Người chơi chủ động rút được sau khi thấy số còn thiếu. Chỉ mở bán đồ tuỳ chọn sau E1.
- Phải đạt đồng thời Lv, sàn từng hệ, tổng bốn hệ, giá kỳ và từ E2 trở đi ít nhất 4 lượt mới kể từ kỳ trước. E1 chỉ cần 2 lượt và tổng 10 điểm để cho phép tự chọn. Chỉ cho biến hình khi thoát nguy cấp, không đang ở trong bài hay một giao dịch. Điểm không bị tiêu. Giá bên dưới là **giá từng lần**, còn sàn và tổng là luỹ kế.

| Kỳ | Lv | Sàn mỗi hệ | Tổng điểm | Drops / Lõi | Thay đổi phải nhìn thấy |
|---|---|---|---|---|---|
| E0 | 1 | 0 | 0 | 0 / 0 | Thân mực, hai râu, đốm má và tính nết sơ sinh |
| E1 | 3 | 0 | 10 | 6 / 2 | Mầm sừng, vây, mai hoặc tua, răng sữa. Đón bóng kiểu mới |
| E2 | 6 | 4 | 40 | 18 / 6 | Dáng di chuyển, độ bè và nhịp nhún đổi rõ |
| E3 | 10 | 8 | 80 | 24 / 8 | Lộ hàm quái vật, toàn bộ dáng chính và động tác đặc trưng |
| E4 | 15 | 14 | 140 | 36 / 12 | Dùng chi phụ khi chăm, bắt đầu lai giữa hai loại mô |
| E5 | 21 | 21 | 210 | 42 / 14 | Lớp mực thứ hai, dấu vết kỳ đầu phát sáng khi xúc động |
| E6 | 28 | 30 | 300 | 54 / 18 | Đột biến khung lớn, chẳng hạn vây mọc dây thần kinh |
| E7 | 36 | 41 | 410 | 66 / 22 | Tua phân nhánh hoặc giáp gập, hoạt cảnh chơi đôi biến đổi |
| E8 | 45 | 54 | 540 | 78 / 26 | Thể nghỉ và thể phô diễn khác nhau, vẫn cùng một cơ thể |
| E9 | 55 | 69 | 690 | 90 / 30 | Dấu đặc hữu trở thành chòm sáng, thêm tư thế gầm |
| E10 | 66 | 86 | 860 | 102 / 34 | Đại quái thú ở Home và một trang truyện toàn cảnh |
| E11 trở đi | +12/kỳ | +19/kỳ | +190/kỳ | 114 / 38 | Luân phiên tái cấu trúc bộ phận và học hành vi mới |

Sau E10, thay hình theo chu kỳ ba kỳ gồm khung → cơ quan → hoạt cảnh/hoa văn. Giữ tối đa hai đặc điểm lớn, một nét quá khứ và dấu sinh. Thay một bộ phận bằng phiên bản trưởng thành khi hết chỗ. Album giữ lại mọi giai đoạn. Tăng nội dung bằng các bộ gene mới có version, không tăng mãi kích thước hoặc số gai. Bắt đầu với E0–E3. Chỉ sản xuất E4–E10 khi qua bài test nhận dạng. Không đưa mốc chưa làm vào bản bán.

**Kết quả kiểm tra số học.** Theo [bảng chạy lại được](pet-evolution/RESULTS.md), nếu 2 phiên × 2 lượt đạt/ngày, chăm đủ, không chi tiêu, E1 ở phiên đầu, E4 ngày 7, E8 ngày 27, E10 ngày 43. Một lượt mỗi ngày sau phiên mở đầu kéo E10 đến ngày 171. Một người chỉ tập Nhanh bị kẹt ở E2 nếu điểm phụ luôn là Mạnh. Có bài bổ trợ thì đạt E10 ngày 65. Chi 60% tiền không giữ quỹ cũng kéo mốc tới ngày 65. Vì vậy cần cả quỹ và bài phụ. Lộ thêm một nguy cơ là người luyện đều liên tục ra hệ cân bằng, chuyên một môn liên tục ra cùng hệ. Mỗi bậc phải có khác biệt về hình khối và cách chơi với đồ cũ ngay cả khi tên hệ giữ nguyên. Theo dõi chênh lệch giữa người bận và người chơi nhiều trước khi sản xuất nội dung dài hạn.

## 7. Tiến hoá phải trở thành một câu chuyện

![Bé thiên Nhanh rồi luyện thêm Trí, từ mầm vây đến Dơi tinh vân](pet-evolution/comic-lineage.png)

Ví dụ trên là một hướng có thể đạt. Hai bảng hình được tạo bằng ImageGen tích hợp, xem [mô tả tạo hình](pet-evolution/ART-PROMPT.md). E1 có vây bé, E3 có cánh và đuôi xẻ, E6 mọc tua cảm giác từ cánh, E10 thành Dơi tinh vân. Đổi từ xanh sang đỏ không xoá lịch sử đó. Chi tiết cách tính, tính hiếm, dáng lai, giới hạn hình, lưu và trả lại dáng đã khoá nằm trong [hồ sơ tiến hoá](pet-evolution/GENOME.md).

**Khi sắp lớn.** Vòng quanh biểu tượng Grow sáng dần. Chạm vào thấy bóng hiện tại cạnh bóng mục tiêu, hai hình môn tác động mạnh nhất và đúng một điều còn thiếu. Có thể thử “Nếu tập thêm hai lượt…” bằng các lựa chọn có thật. Khi đã đủ, cho xoay xem hình dự kiến, bật màu bẩm sinh, xem chi phí và dòng **Shape stays. Colors can change.** Biết trước hình khó đổi, giữ bí mật tiếng gầm, động tác và cú chốt hài hước. Đóng bảng không trừ gì.

**Khoảnh khắc biến hình 6–8 giây.** Chạm giữ để xác nhận, lưu trước khi diễn. Khung truyện 1 cho thấy món đồ quen. Khung 2 cơ thể co vào giọt mực, râu và mắt vẫn ló ra. Khung 3 mực tràn viền, sừng đội lên hoặc vây xé khung, màu phụ chạy từ lõi ra đầu chi. Khung cuối cắt về toàn cảnh, quái vật gầm rồi hắt hơi, rơi một chiếc bóng xuống và đỡ bằng phần vừa mọc. Dùng âm thanh đồng bộ với tư thế. Có bỏ qua, giảm chuyển động và xem lại. Không chớp toàn màn hình.

**Khoe có nội dung.** Lưu tự động một trang truyện cục bộ gồm lúc nhỏ, trò đã học, quái vật bây giờ. Một nút đổi giữa “Đoán cách nuôi” chỉ thấy bóng và “Lật trang” thấy dáng thật cùng 2 biểu tượng môn. Giai đoạn sau thử clip dọc 6–9 giây cùng một động tác qua 3 kỳ. Câu mở gợi ý “Mine grew wings playing catch. What did yours grow?”. Cho hai người thi cùng thử thách, chẳng hạn nuôi hai bé xuất phát giống nhau trong hai kỳ và so cách biến đổi. Thử thách dùng công thức chung, không sao chép ID hoặc pet của người khác.

**Giới hạn chia sẻ.** Bản thử chỉ xem trong album. Trước khi xuất ảnh ra ngoài cần luồng người lớn phù hợp, xem trước và chủ động chọn nơi chia sẻ. Mặc định bỏ tên tự nhập, thông tin tài khoản, tuổi, vị trí, mã cá thể, mã thiết bị và metadata. Không bảng tin công khai, chat, ảnh thật, đổi pet, phần thưởng buộc chia sẻ hay bán độ hiếm. Không bật theo dõi để đo viral cho trẻ. [Hồ sơ triển khai và kiểm tra](pet-evolution/DELIVERY.md) ghi rõ cách kiểm chứng.

**Quyết định làm trước.** Thử ngay một buổi hai người nuôi cùng giống, mỗi người chọn cách tập. Cất màu và mũ rồi hỏi ai nhận ra con mình. Nếu người chơi chỉ nhớ “con xanh”, sửa hình và hành vi trước khi xây thêm nội dung.
