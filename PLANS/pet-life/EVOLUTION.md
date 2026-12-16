# COghe · Làm sao một sinh vật có thể mang dấu của người nuôi?

[Trở về GDD](../COGHE_PET_LIFE_GDD.md) · [Phép thử sinh dáng](genome.cjs) · [Kế hoạch kiểm chứng](CHECKS.md)

**Tài liệu nội bộ cho thiết kế, mỹ thuật và lập trình.** Không đưa bảng họ, công thức, hình mẫu, màu tương lai hoặc dự đoán vào UI người chơi. Tất cả tên họ chỉ để đội sản xuất thống nhất. Tên bé do người chơi đặt có thể giữ suốt đời.

## 1. Ba trường hợp phải phân biệt được

- **Cùng một bé, hai cách tập.** Một bé hay chạy và ép mình qua khe mọc màng lướt. Nếu kỳ sau chuyển sang tạo hình, mép của chính màng ấy tách thành những dải lụa có thể tết rổ. Nếu chuyển sang sức mạnh, gốc màng dày lên và cuộn thành hai tấm vai để húc. Dấu má và cách cười vẫn còn.
- **Cùng điểm và cùng màu, hai chủ khác nhau.** Một chủ thích búng bóng cao, bé thường vươn lên. Chủ kia hay lăn bóng trên sàn, bé thường hứng sát đất. Một con mở vây thành chiếc dù cao, một con có hai diềm ngang như yếm bắt bóng. Khi cất bóng đi, dáng gập vây vẫn khác.
- **Cùng lịch sử, hai lần mở lại.** Một lần lột xác cho đúng một kết quả. Khởi động lại, chơi offline hoặc bỏ qua hoạt cảnh không đổi cá thể, kết quả hay chi phí.

Thiết kế chấp nhận hai sinh vật có thể gần giống nhau. Tập trung vào khả năng nhận ra bé của mình, đồng thời cho người chơi kể được vì sao nó lớn lên như vậy. Không cần tài khoản hoặc máy chủ đăng ký kiểu dáng.

## 2. Thứ gì quyết định cơ thể?

| Lớp | Dữ liệu | Tác động nhìn thấy | Bất biến |
|---|---|---|---|
| Khi nở | Khoá ngẫu nhiên 128 bit tại máy, khác mọi ID thiết bị | Kiểu thân, râu, đuôi, dấu má, hướng vươn | Ít nhất một dấu khuôn mặt và một đường biên giữ tới E9 |
| Sự trưởng thành | E0–E9 | Nấc tổ chức cơ thể, cách di chuyển, hành động mới | Một lần lớn phải đọc được cả khi xem bằng bóng đen |
| Luyện tập | Bốn điểm trọn đời và phần tăng từ lần lột xác trước | Họ giải phẫu, tỷ lệ khối và chi, sắc nhấn | Điểm không bị tiêu hoặc đặt lại |
| Chăm sóc | Các kiểu ăn, tắm, nghỉ và chơi thực hiện trong kỳ | Mặt, mép chi, cách gập, sắc nóng/lạnh và phản xạ | Không cần mua món đặc biệt hay bỏ đói để lấy hình |
| Ký ức | Cơ quan nổi bật kỳ trước, trò thích nhất, cử chỉ quen | Một nét cũ chuyển công năng, một cách đáp lại riêng | Không ghép tất cả cơ quan cũ lên một thân |
| Làm đẹp | Mực phủ, mũ, vật nhỏ, bối cảnh | Tùy chỉnh sau khi sinh màu | Trả về màu gốc được. Không bán đổi khung thân, không làm mất mũ |

Bốn thanh ngay lúc lột xác thường đều cao. Dùng chúng để xác nhận sức khoẻ. Lấy **những hành động thật trong cả kỳ** để tạo diện mạo, tránh hàng loạt bé cùng có một vẻ vì đều được tắm và ăn trước lúc tiến hoá.

### Tín hiệu chăm sóc có thể quan sát

| Nguồn | Ghi nhận hợp lệ | Hệ quả qua một kỳ | Ví dụ sau lột xác |
|---|---|---|---|
| Ăn | Bé bắt món từ xa hay nhận sát miệng. Chỉ tính món ăn làm No tăng | Ưa bắt thì gò má mở hai bên, ưa đút thì túi má gọn phía trước | Khi đưa táo từ xa, hai má xoè như cái phễu |
| Tắm | Vệt cọ chủ đạo là vòng hay dọc, chỉ tính lần tắm có tăng Sạch | Mép chi cong tròn hay chia gân dọc. Hướng vân phụ chạy theo đường lau | Xoay người giũ nước thành một vòng tròn |
| Nghỉ | Số điểm năng lượng thực hồi nhờ nắng và giấc ngủ thường | Dịch bảng màu gốc ấm/lạnh và thay cách mở chi đón sáng | Bé quen nắng tự duỗi vây về cửa kính |
| Vui | Bóng bổng/sệt, bên đón, nhịp đồ chơi hoặc vuốt êm | Vị trí mọc cao/thấp, bên chủ động và động tác chào | Tự ném bóng về phía trái chủ hay đỡ |

Mỗi bữa ăn, lần tắm hay ván chơi có một phiếu theo kết quả thành công. Hạn chế thống kê kiểu chơi ở ba ván được ghi đầu tiên mỗi đồ chơi trong một lượt ghé. Chia lượt ghé bằng khoảng nghỉ ít nhất 30 phút. Không lưu đường ngón tay, vị trí thật hoặc âm thanh. Hoạt động không có dữ liệu dùng đặc điểm bẩm sinh. Ngang phiếu giữ nét cũ nếu có, nếu chưa có dùng khoá nở. Sự kiện phục hồi bắt buộc không ban đặc điểm đặc biệt. Không có hệ hình hiếm vì xao nhãng thú cưng, đồng ý theo dõi hay trả tiền.

### Màu gốc, màu nắng và lớp nhuộm

- Mạnh thiên san hô, Linh hoạt thiên ngọc lam, Sáng tạo thiên tím lan, Bền thiên hổ phách. Họ lai dùng hệ trội làm nền nhấn, hệ thứ hai làm gân. Màu chính có thể điều chỉnh bởi sắc tố, vẫn nhận hệ bằng hình.
- Thân mực tối giữ khoảng 60% diện tích, mảng màu khoảng 30%, chi tiết sáng khoảng 10%. Ánh sáng và độ tương phản quanh mắt được kiểm độc lập. Nắng làm ấm nhanh trên da, sau đó lắng dần. Dùng màu gốc đã chốt khi quay lại, trừ phần sắc tạm thời còn hoạt động.
- Chỉ số nhiệt trong kỳ bằng `(nắng + 10) / (nắng + ngủ + 20)`. Không hồi lần nào cho 0,5. Dùng nhiệt độ để pha giữa hai biến thể lạnh và ấm do hoạ sĩ duyệt cho từng họ. Hồi 80 bằng nắng và 20 bằng ngủ cho 0,75. Đảo lại cho 0,25. Không tính số quảng cáo, chỉ tính điểm thực hồi.
- Sau tiến hoá cho xem màu gốc trước, có nút mặc lại bộ cũ. Mực phủ không thay hình. Nếu sừng và mũ trùng chỗ, dùng điểm neo thay thế hoặc cất mũ an toàn vào tủ.

## 3. Bốn môn tạo thành nhiều hướng hình thể

Thứ tự dữ liệu luôn là **Mạnh · Linh hoạt · Sáng tạo · Bền**. Ví dụ chữ S trong bảng họ là Sáng tạo. Không suy diễn từ chỉ số Trí của bản trước.

| Họ | Dáng nhìn từ xa | Phản ứng mới ở nhà | Biểu diễn khi tập, ngoài va chạm |
|---|---|---|---|
| M · Búa con | Vai bè, gốc sừng uốn, chân đế thấp | Hất bóng bằng vai, lấy trán gõ trống | Hai vai cuộn trước khi dồn lực |
| L · Cá lướt | Thân giọt, vây vuốt, đuôi xẻ | Khép hai vây đón bóng từ trên | Ép vây về sau khi bật |
| S · Mực vẽ | Tua mềm uốn vòng, mép hình ruy băng | Tết rổ, dùng đầu tua chấm tranh | Vẽ lại hình vừa khớp khi kết thúc |
| B · Mai núi | Vòm lưng, tấm mai mềm chồng lên nhau | Cuộn giữ bóng, rung mai theo tiếng ru | Gân lưng sáng theo nhịp thở |
| ML · Sừng gió | Gốc vai nặng kéo thành hai cánh cong | Chuyền bóng bằng cách xoay nghiêng | Gập sừng trước khi chui |
| MS · Kìm mực | Hai thuỳ to tách thành ngón mềm | Bóp quả táo thành lát rồi chia cho chủ | Cuộn chi theo vạch đẩy |
| MB · Tê giác đá | Sừng ngắn, thân rộng và mai gồ | Nằm xuống làm cầu cho bóng lăn | Vân giáp khép lại lúc nén |
| LS · Dơi lụa | Màng bay có mép tết thành túi | Đan màng thành võng đỡ bóng | Mép màng vẽ đường uốn sau cú bật |
| LB · Rùa bay | Mai dẹt mở sang hai bên | Quạt bong bóng thành một vòng | Mai xếp khi tiếp đất |
| SB · Ốc đèn | Mai xoắn, tua đèn có đầu tròn | Chiếu hình quen lên tường đêm | Đèn nháy nhẹ sau mỗi trạm |
| X · Nhật thực | Hai cung mực ôm thân, có một khe lệch mang dấu sinh | Hai cung phối hợp cách đỡ và trả bóng | Hai cung khép thành dấu tròn khi hoàn tất |

Có 11 **hướng dựng hình**. Mỗi hướng có nhiều tỷ lệ, điểm neo và cách dùng. Hệ cân bằng chọn nét phụ theo trò quen, đường biên giai đoạn trước và hạt giống. Không ép một trong hai phong cách “ngầu” và “dễ thương” thành phần thưởng tốt hơn. Bé nổi bật kiểu gai lớn vẫn có thể ngượng nghịu, mê khăn bông. Bé tròn đáng yêu vẫn có thể là cá thể sức mạnh.

### Cách chọn và chuyển hướng

1. Khi đủ điều kiện và người chơi xác nhận, lấy tổng suốt đời T, ảnh chụp ở lần trước B và hiệu D = T − B. E0 dùng B bằng 0. Từng giá trị chỉ tăng, lưu số nguyên đủ lớn. Luôn cần lượt mới, nên tổng D dương.
2. Điểm trọng số thứ i trên 10.000 bằng `round(3500 × Tᵢ / ΣT + 6500 × Dᵢ / ΣD)`. Làm tròn nửa lên một lần mỗi môn. Xếp giảm theo trọng số, rồi D, rồi thứ tự bốn môn. Dùng số nguyên đủ rộng để so biên, không dùng phần trăm hiển thị.
3. Cao nhất trừ thấp nhất ≤1.000 thì vào họ cân bằng. Nếu không, hệ thứ hai ≥2.800 và cách hệ đầu ≤1.400 thì tạo họ lai. Còn lại theo hệ đầu. Chỉ số ngoài hai hệ chính vẫn ảnh hưởng tỷ lệ. Ví dụ tỷ lệ phát triển cơ quan tương ứng bằng `1 + 0,5 × trọng số / 10.000` trước khi chặn theo vùng an toàn. Không tăng collider.
4. Chọn điểm neo hợp lệ từ khung, mép, đuôi, râu, tư thế. Nét lớn của kỳ trước phải còn nhìn thấy, có thể gập lại hay đổi công năng. Giữ tối đa hai khối phụ chính và một dấu cũ. Nếu trùng họ liên tiếp thì đổi ít nhất một đường biên lớn và một tương tác. Nếu đổi họ, mọc dọc gân cũ để mắt kịp nhận ra cùng một con.
5. Chặn vùng mắt, miệng và mặt bàn. Thử theo thứ tự cố định tối đa tám tổ hợp tương thích, sau đó dùng phương án an toàn cùng họ. Ghi lại mẫu đã chọn và phiên bản. Không tạo lại khi khởi động, nhuộm, đổi máy bằng save hợp lệ hay cập nhật game.
6. Mỗi tham số bẩm sinh lấy luồng băm riêng. Mẫu tính dùng bốn khung thân, năm cặp râu, năm kiểu đuôi, bốn mép chi. Thêm độ xoè −18° đến +18°, chênh lệch hai bên tối đa 8% và độ cong đuôi −15° đến +15°. Đây là phạm vi thử, phải hiệu chỉnh theo hình thật. Tránh dịch chi nhỏ 1° rồi tính thành loài mới.

**Ví dụ tính được.** E3 đã có [20, 70, 20, 15]. Trước E4 đạt [30, 110, 60, 25]. Phần mới [10, 40, 40, 10] cho trọng số [11,17%, 43,11%, 35,33%, 10,39%]. Linh hoạt và Sáng tạo cùng mạnh, tạo Dơi lụa. Nếu đổi phần mới thành [10, 70, 10, 10], vẫn đủ tổng 225 và sàn 11. Hướng chính vẫn là Cá lướt. Cả hai lịch đều đi từ cùng một cơ thể. Giải thích chỉ xuất hiện sau khi chốt.

### Một cá thể đi suốt chín lần

Đây là ví dụ nội bộ để đạo diễn chuyển động. Kết quả thật theo lịch từng người.

| Lần | Hình thay đổi | Một việc hai đứa làm được cùng nhau |
|---|---|---|
| E0 | Hai râu, đốm má trái, đáy thân xòe | Đỡ bóng bằng bụng, thường chậm một nhịp |
| E1 | Mầm vây đội lên ở bên hay đón | Búng quả bóng bật lại thay vì lăn kềnh |
| E2 | Vây gập có mép. Thân lúc nghỉ nghiêng về trái | Chạm mép vây, bé quạt bóng lăn về chủ |
| E3 | Đuôi xẻ cân bằng, thân nhẹ như giọt nước | Bắt bóng cao và lộn một vòng, vẫn chớp mắt ngượng |
| E4 | Tập tạo hình, mép vây tách dải | Vuốt ngang hai dải, bé tết võng hứng bóng |
| E5 | Hai dải thành túi. Đốm má cũ lặp trên thành túi | Chạm túi, bé giấu rồi nhả ra một quả bóng |
| E6 | Lưng nâng cao, túi gập sát khi đi và bung rộng khi chơi | Hứng bóng bằng túi rồi thả vào trống |
| E7 | Mép túi phân nhánh, đuôi trở thành dùi thứ hai | Bé đáp lại nhịp trống chủ thường gõ |
| E8 | Thu vào vừa chiếc giường, đứng dậy xoè thành vòm | Giữ ngón để cùng bé biểu diễn, thả cho bé cuộn sát tay |
| E9 | Cánh mở thành vòm sao, túi trái và hai râu vẫn nhận ra | Bé chủ động lấy bóng, đón bằng túi, gõ đúng nhịp trống rồi nghiêng má trái chờ vuốt |

## 4. Đạo diễn lần lột xác

| Thời gian | Cơ thể, máy quay và âm thanh |
|---|---|
| Trước 0 giây | Kiểm tra lại điều kiện, tính kết quả và ghi giao dịch thành công. Nếu ghi lỗi giữ nguyên mọi thứ, cho thử lại |
| 0–1,2 giây | Bé chạm ngón tay chủ. Một âm lấy từ món đồ hai đứa thường dùng. Cận dấu má |
| 1,2–2,6 | Hạt co quanh tâm, râu vẫn thò ra. Camera lùi đủ khung, giữ mặt trong vùng an toàn |
| 2,6–4,8 | Khối mô dồn tới điểm neo, nảy mầm rồi mở đường biên mới. Màu chạy từ lõi tới đầu chi. Bé tự nhìn nó |
| 4,8–6,5 | Đặt trọng lượng xuống, nén và nảy một lần. Dừng đủ lâu để nhìn dáng mới. Một tiếng gầm nhỏ rồi hắt hơi |
| 6,5–8 | Bé chủ động mang đồ chơi quen đến. Trả quyền cho người chơi. Không pop-up che nhân vật |

Có bỏ qua, xem lại và chế độ giảm chuyển động. Nhảy thẳng tới tư thế cuối không trả thêm thưởng. Không chớp sáng toàn màn hình. Chỉ dùng một cụm âm thanh nổi bật mỗi nhịp.

## 5. Album và lý do để khoe

**Trang của tôi.** Mỗi lần lưu ba dữ kiện nhỏ gồm dáng trước, dáng sau và hành động quen. Khi mở, phát lại cùng cử chỉ trên hai dáng. Một dòng ngắn có thể đọc được như “You kept tossing high. I learned to catch.” Nếu không có cú ném, dùng động tác thật khác. Chưa có dữ liệu thì chỉ ghi lần lớn, không sáng tác lịch sử.

**Đố bạn.** Người chơi chọn một lần đã xảy ra và mời người xem đoán trò hai đứa từng hay chơi. Chạm để lật xem lại một kỷ niệm cũ. Không dùng tính năng này để hé lộ lần tới.

**Khoe ra ngoài.** Đợt đầu chỉ xem album trên máy. Sau kiểm tra riêng tư mới thử thẻ dọc và clip 6–9 giây qua giao diện chia sẻ của hệ điều hành do người dùng chủ động mở, có bước người lớn khi phù hợp. Chỉ hình thú, hoạt động và mốc, bỏ tên nhập tay, ID, vị trí, thời điểm thật và metadata. Không bảng tin, nhắn tin, danh bạ, ảnh người chơi, thưởng vì chia sẻ hay ép đăng nhập.

**Sau E9.** Thêm động tác đôi giữa hai món đồ người chơi đã có, ví dụ nảy bóng vào trống theo nhịp. Có thể quay lại kỷ niệm cũ dưới hình dạng hiện tại, lưu một màn biểu diễn mới cạnh ký ức ban đầu. Hình thái trưởng thành vẫn có lý do để người chơi mở game.
