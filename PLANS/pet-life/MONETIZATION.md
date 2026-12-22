# COghe Pet Life · Kế hoạch kiếm tiền và phát triển vòng chơi

> **Cập nhật 02** · [Thiết kế mới về banner, xen kẽ, trợ lực Campaign và thời gian tiến hoá](campaign-ads/PLAN.md) · [Mở mô phỏng](campaign-ads/index.html). Các kịch bản trong bản 01 dưới đây được giữ để so sánh.

**Bản đề xuất để duyệt · 22/12/2026 · iOS và Android · Nhánh `codex/coghe-pet-life`**

[Mở bản duyệt và thay số liệu](monetization/review.html) · [Kết quả thử ví Drops](monetization/wallet.csv) · [Thiết kế game](../COGHE_PET_LIFE_GDD.md) · [Mục lục hình thái trong dự án](../../README.md)

## 1. Quyết định sản phẩm

**Món đầu tiên đáng bán là một sân khấu để người chơi khoe chính con pet mình đã nuôi.** Người chơi phải nhận ra bé của mình qua dáng đứng, cách chào, màu chóp sừng và những gì cả hai đã trải qua. Một phông nền đẹp cho mọi pet chưa đủ. Một cảnh đáp lại hành vi riêng của bé sẽ đáng mua hơn.

Ví dụ khi người chơi chạm kính trong cảnh Thuỷ cung, bé có xúc tu gõ lại theo nhịp rồi đàn cá xếp hình vòng tròn. Bé có sừng ghé đầu làm cá tách thành hai luồng. E0 áp hai mắt vào kính, thổi một bong bóng. Gói cảnh dùng được từ nhỏ đến lớn. Mỗi lần tiến hoá tạo thêm lý do quay lại món đã mua.

| Đề nghị duyệt | Phạm vi | Điều kiện |
|---|---|---|
| **Làm trước** | Hồ sơ tuần, Album trước/sau, khung mua bằng Drops, một cảnh dùng thử, hai gói mua một lần | Chứng minh người chơi tự mở lại Album và thích lưu ảnh |
| **Thử tiếp** | Một video tự chọn để mượn cảnh, chỉ cho nhóm người lớn hợp lệ | Quà chắc chắn, chủ động chọn, đủ điều kiện nền tảng và bảo mật |
| **Để công tắc tắt** | Banner, quảng cáo xen kẽ, Remove Ads | Mỗi vị trí phải chứng minh tăng thu sau khi tính người bỏ chơi |
| **Hoãn** | Studio Club trả theo tháng | Có nguồn lực làm cảnh mới đều và đủ người trả phí để nuôi nội dung |
| **Loại khỏi kế hoạch** | Mua dòng tiến hoá, đổi kết quả ngẫu nhiên, hộp may rủi, bán hồi sức lúc kiệt quệ, mua sao, ép xem quảng cáo để chơi tiếp | Những món này làm suy yếu giá trị của quá trình nuôi hoặc gây áp lực khi pet gặp vấn đề |

**Ba điều cần phê duyệt trước khi viết SDK** gồm phạm vi bản thử trên, đối tượng phát hành thực tế và phát hành Pet Life thành app riêng hay nâng cấp Alien Pet. Đề xuất app riêng trong giai đoạn thử để giữ nguyên game và tiến độ cũ. Nếu nâng cấp tại chỗ, cần kiểm kê người mua cũ, bảo toàn quyền lợi và có kế hoạch chuyển hồ sơ riêng. Chưa có thay đổi ở game, SDK, cấu hình store hoặc chiến dịch.

## 2. Những gì game đã có và thiếu

Khảo sát dựa vào mã nguồn và mô phỏng tiến trình của **Pet Life**, tách với [kế hoạch Escape Puzzle đời trước](../COGHE_MONETIZATION_PLAN.md). Tài liệu cũ mô tả sản phẩm khác. Chưa có dữ liệu doanh thu, người trả tiền hoặc tỷ lệ xem của Pet Life dùng được cho dự báo.

| Vị trí đang có | Giá trị người chơi nhận được | Đề xuất |
|---|---|---|
| Intro → C01–03 → đói → ăn táo → tắm → bóng → E1 | Lần đầu nhận ra pet cần mình | Bảo vệ toàn bộ chuỗi. Tự lưu tấm hình đầu tiên, không mở cửa hàng, không kèm ưu đãi |
| C04 và ba lượt luyện → E2, Ink Lab | Người chơi bắt đầu định hình cá thể | Tự tặng ảnh đôi, hiện một dấu nhỏ trong Album. Giữ tiêm, pha màu, màu gốc và xem lại miễn phí |
| Home xoay 360°, ăn, tắm, ngủ, nắng, đồ chơi | Không gian tương tác trực tiếp | Trang trí phía sau và quanh pet. Không treo quảng cáo gần bàn tay, nút điều hướng hay mặt pet |
| 20 phòng Campaign | Nguồn XP chính. Thắng ba sao cộng 3 Drops ngoài hướng dẫn và chế độ tập thử nếu đủ điều kiện | Thêm mục tiêu phụ khi chơi lại. Không chèn quảng cáo ở Next, Retry, cứu thiếu oxy, lúc nhiễm ký sinh hoặc lúc chuyển sang chăm sóc |
| 57 bài luyện thuộc 4 môn | 9 trò × 4 hạng và 21 bài khác. Đây là số bài, nhiều bài dùng chung cơ chế | Cho người chơi chọn một tổ hợp 3 bài đã mở để tạo thành một buổi có kết thúc rõ ràng. Giữ chọn bài lẻ |
| E0 → E10, 12 dòng, lịch sử chăm, Album, ảnh so sánh và tô mực | Nguồn nội dung có tính cá nhân cao nhất | Phông tương tác, tư thế, thiệp, đồ chơi có phản ứng riêng theo giải phẫu. Giữ bí mật hình thái kế tiếp |
| Sau E10 | Không còn lý do tích tinh thạch để lột xác, dễ mất mục tiêu dài hạn | Tủ kỷ niệm, thử thách tuần, điền bộ động tác và góc chụp theo những hình thái đã có |
| Cài đặt/tuổi/nghỉ | Game chạy offline. Chọn tuổi và cài đặt đang hứa không quảng cáo, không theo dõi. Nút xem quảng cáo bỏ ngủ là nút test | Tách bản lab khỏi production. Thay thông tin quyền riêng tư và kiểm tra độ tuổi trước bất kỳ SDK nào. Gỡ nút mô phỏng ở bản phát hành |

**Mã đối chiếu** gồm [mở đầu và thời lượng](../../README.md), [tiến trình, ví tiền, ngày và XP](../../Studies/PetLife/Assets/Model/PetLifeModel.cs), [bảng hạng](../../Studies/PetLife/Assets/LifeRecords.cs), [bài luyện](../../Studies/PetLife/Assets/LifeTrain.cs), [Album và xuất ảnh](../../Studies/PetLife/Assets/LifePortrait.cs), [đổi màu](../../Studies/PetLife/Assets/LifeInking.cs), [ngủ và chăm](../../Studies/PetLife/Assets/LifeCare.cs), [màn thắng](../../Studies/PetLife/Assets/LifeVictory.cs), [chơi tiếp](../../Studies/PetLife/Assets/LifeContinue.cs), [lựa chọn tuổi](../../Studies/PetLife/Assets/LifeGame.cs).

### Tham chiếu thị trường

- [Pou trên Google Play](https://play.google.com/store/apps/details?hl=vi&id=me.pou.app) đặt cho ăn, vệ sinh, mini game, thay ngoại hình và đổi hình nền vào cùng một vòng nuôi. Với COghe, phòng và đồ chơi nên phản ứng theo cá thể để tạo khác biệt.
- [My Talking Tom 2 trên App Store](https://apps.apple.com/us/app/my-talking-tom-2/id1337578317) kết hợp kỹ năng, đồ chơi, trò ngắn và tuỳ biến. Bài học cho COghe là món mới phải có hành động mới để người mua nhìn thấy ngay trong phiên đầu.
- [Neko Atsume 2 trên App Store](https://apps.apple.com/us/app/neko-atsume-2/id6499131935) có Cat’s Club gắn với tính năng chăm sóc và cá thể riêng. Với Pet Life, tính cá nhân đã là lời hứa cơ bản. Club nên cung cấp nội dung biểu diễn mới hàng tháng, giữ mọi hình thái trong tuyến chơi miễn phí.

Các trang sản phẩm cho thấy tính năng được công bố. Chúng không cung cấp tỷ lệ mua, eCPM hay mức lợi nhuận dùng được cho kế hoạch này.

## 3. Sửa vòng chơi để người chơi muốn ở lại

### Tại sao ưu tiên chơi lại

Ba phòng đầu cho 8 XP mỗi phòng. C04–20 cho 20 XP mỗi phòng khi thắng lần đầu. Tổng **364 XP, khoảng 10,9%** ngưỡng 3.350 XP của Lv86 ở E10. Sau C10 đã có nhiệm vụ quay vòng, thưởng 20 XP theo cửa sổ 24 giờ và 8 XP ở lượt thích hợp. Chỉ chơi các phòng lần đầu sẽ không đủ nuôi bé tới E10.

Trong một lịch mô phỏng tới E10, người chơi thắng 183 lượt Campaign và 182 lượt luyện. Ngay cả khi qua đủ 20 phòng, ít nhất 163 lượt thắng Campaign sẽ là chơi lại. Nếu chỉ có trang phục để bán mà mỗi buổi chơi vẫn lặp y hệt, cửa hàng sẽ sớm mất khách quay lại.

### Tính năng A · Hồ sơ tuần miễn phí

Mở sau E2. Mỗi hồ sơ là một tấm ảnh còn thiếu ba chi tiết. Chăm sóc tạo biểu cảm, luyện tập tạo một động tác, Campaign mở bối cảnh. Làm đủ ba việc sẽ thấy chính bé diễn lại trong ảnh. Được lưu ảnh ngay. Lần đầu hiện ngay trong Album, không cắt luồng Next.

| Hồ sơ ví dụ | Chăm sóc | Luyện tập | Campaign | Món sưu tầm miễn phí |
|---|---|---|---|---|
| Chạm mặt kính · E2 | Chơi bóng hoặc xoa đầu khi cần | Thắng một bài mở sẵn như Candy Vault | Qua một phòng đã mở và nhặt ít nhất một sao có thể lấy | Vệt tay nhỏ trên kính và bé vẫy chào |
| Dưới làn nước · Đã mở phòng nước | Tắm sạch khi phù hợp, hoặc chơi với bong bóng | Một lượt Bubble Dive | Qua một phòng nước còn oxy, không bắt buộc ba sao | Bóng cá đi ngang khung và bé thổi bong bóng |
| Kỷ lục cá nhân · E6+ | Hoàn thành một tương tác bé thích | Bằng hoặc hơn kỷ lục hạng hiện tại, có lựa chọn thắng 2 lượt thường | Lấy thêm một sao còn thiếu hoặc lặp lại phòng đã đủ sao | Bảng thành tích riêng và dáng ăn mừng theo cơ thể |
| Album trưởng thành · E10 | Chọn một động tác cũ trong Album | Hoàn thành hai môn khác nhau đang mở | Thắng một phòng quay vòng với mục tiêu phụ tự chọn | Ảnh ghép E0, hình thái yêu thích và E10 |

Quy tắc vận hành đề xuất

1. Tuần tính theo lịch thật, không tăng khi ngủ hoặc xem video. Cứ 7 ngày mở một chủ đề, giữ hồ sơ cũ trong thư viện đến khi xong. Không phạt bỏ ngày, không có đồng hồ doạ mất quà.
2. Lọc theo phòng, vật phẩm và khả năng người chơi đã mở. Nếu mục tiêu bị khoá hay pet đã đủ sạch, cho đổi miễn phí sang việc tương đương. Không yêu cầu làm bé đói, bẩn hay kiệt sức. Nhiệm vụ chăm sóc không cộng XP ngoài luật hiện hành.
3. Mỗi việc chỉ đóng dấu một lần. Ghi cùng lần lưu kết quả. Tặng vật trang trí cố định, không thêm tinh thạch hay cộng XP lặp. Phân biệt thắng thật, chạy thử, xem lại Album và lượt hủy.
4. Ưu tiên sử dụng phòng hiện tại và điều kiện phụ. Chỉ dùng mục tiêu bắt được bằng dữ liệu thật. Bài né ký sinh, kỷ lục thời gian hay chuỗi không chạm phải có bộ đếm và kiểm thử khả thi trước khi đưa vào.
5. Bản thử đầy đủ dùng 4 chủ đề làm sẵn, luân phiên theo danh sách nội bộ. Chưa cần tài khoản, bảng xếp hạng hoặc tải nội dung từ mạng.

### Tính năng B · Studio của riêng bé

- **Lần đầu** lưu lại E0, E1 và E2 từ các ký ức đã có. Chạm lật ảnh cũ và mới. Thử xoay, chọn màu gốc hoặc màu đã tiêm. Giữ toàn bộ chức năng xuất PNG cơ bản.
- **Mỗi tuần** khi mở bối cảnh, xem hành động của pet theo hình thái. Dùng thư viện động tác chung có điểm bám ở thân, chi, mắt và đầu. Râu hoặc xúc tu thiếu thì chuyển sang hành động bằng thân. Không kéo dài chi vật lý, không thay đổi lực bật hoặc va chạm.
- **Dùng thử** mở bản xem trước ngay trên pet hiện tại. Cho xem trọn cảnh và quay về miễn phí. Quyền mua mở khả năng dùng lâu dài và xuất ảnh bằng cảnh đó. Không lộ hình thái tương lai hoặc gợi ý mua để đổi kết quả tiến hoá.
- **Lưu và khoe** ưu tiên ảnh chụp cục bộ, không có tên thật, ID, vị trí, logo quảng cáo hay nút đăng bắt buộc. Chia sẻ ra ngoài qua bảng hệ thống chỉ sau thao tác chủ động, có kiểm soát phụ huynh khi cần. Chưa mở chat, UGC công khai, mời bạn đổi quà hoặc bảng xếp hạng trẻ em.
- **Giá trị sau E10** biến ảnh cũ thành hoạt cảnh mới bằng một phông khác. Người mua gói một lần vẫn dùng được với những ký ức trước đó. Ảnh đã xuất thuộc về người chơi kể cả sau khi dừng thuê bao.

### Tính năng C · Buổi tập ba bài

Từ E3, thêm lựa chọn nhỏ trong Training. Người chơi chọn ba bài đã mở, có thể đổi bài, dừng và quay lại. Chi phí năng lượng tính từng bài như hiện tại. Không thu trước 18 năng lượng. Mỗi bài lưu thưởng ngay, tiếp tục thẳng nếu đủ điều kiện. Nếu cần chăm sóc, giữ vị trí để trở lại. Kết thúc ba bài mới có bảng tổng kết riêng, kèm ảnh bé ăn mừng và kỷ lục. Có thể tắt chế độ này và chơi từng bài bình thường.

**Lợi ích cần kiểm chứng** là tăng số buổi tập chủ động và giảm mệt mỏi khi phải chọn bài. Làm bảng tổng kết vì người chơi cần xem thành tích. Nếu tính năng không hấp dẫn, loại cả vị trí quảng cáo gắn với nó.

## 4. Kinh tế miễn phí và thử sức chịu của ví

### Những luật nên giữ

- Táo miễn phí, năm món khác tốn 2–5 Drops. Chín đồ chơi có năm món không mất Drops và bốn món giá 8, 10, 14, 20. Chi phí mua trọn bốn món là 52 Drops.
- Mỗi đơn vị luyện cộng 5 điểm tập, 5 Drops và trước E10 thêm 1 tinh thạch. Tối đa 3 Drops mỗi đơn vị được đưa vào phần dành cho lần tiến hoá tiếp. Lượt đầu ở E1 tính hai đơn vị. Từ E2 có lượt ba đơn vị theo 24 giờ thực. Bốn lượt thắng luyện đủ điều kiện trong cửa sổ 24 giờ cho thêm 2 XP mỗi lượt.
- Mốc E10 cần 1.790 điểm tập với từng môn ít nhất 89. Tổng giá mười lần lột xác là 1.074 Drops và 358 tinh thạch. **358 đơn vị, tính cả quà nhập môn, tạo 1.790 Drops, còn 716** trước thưởng sao, số đơn vị vượt ngưỡng và các khoản mua tuỳ ý. Điều kiện mới ở từng giai đoạn vẫn áp dụng.
- Một lượt thường dùng 6 năng lượng. Với 100 điểm và thêm tối đa 30 từ nắng, người chơi có thể hoàn thành 16 hoặc 21 lượt nếu đảm bảo thức ăn và các điều kiện khác. Chi phí ba phòng mở đầu là 2 mỗi phòng. Ngủ bắt đầu ở 30 giây, tăng 60 giây mỗi level, tối đa 1 giờ. Ngủ xong tăng ngày nuôi. Quảng cáo bỏ ngủ có thể tác động cả tiến hoá và lượt phơi nắng.
- Tách ba đồng hồ. Ngày nuôi thay đổi sau ngủ. XP và lượt ba đơn vị dùng thời gian thực. Hạn mức quảng cáo cũng theo thời gian thực. Không cho đổi ngày bằng quảng cáo hay chỉnh đồng hồ để nhân quà.

Nguồn tính từ [mốc PetGate](../../Studies/PetLife/Assets/Model/PetState.cs), [luật thưởng, dự trữ và giấc ngủ](../../Studies/PetLife/Assets/Model/PetLifeModel.cs), [bài kiểm tra tiến trình](../../Tools/Tests/PetCampaign.cs).

### Tủ trang trí dùng Drops

Mỗi mốc bổ sung một món **mua vĩnh viễn bằng Drops chơi được**. Giá dự thảo theo số dư. Chủ động chọn món, không mua tự động. Không đụng vào tiền đã dành cho tiến hoá. Nếu không đủ, hiển thị số còn thiếu và đường chơi kiếm Drops miễn phí. Không gợi ý nạp.

| Mốc | Món mới | Giá | Ngày trong lịch thử | Giữ toàn bộ | Mua đồ chơi và trang trí | Thêm tối đa 4 Drops chi tiêu/ngày |
|---|---|---:|---:|---:|---:|---:|
| E2 | Ảnh đôi đầu tiên | 0 | 1 | 10 | 10 | 10 |
| E3 | Khung dấu tay | 8 | 2 | 24 | 16 | 8 |
| E4 | Đèn bàn phát sáng | 12 | 6 | 53 | 25 | 1 |
| E5 | Bình sủi bọt | 20 | 11 | 102 | 44 | 0 |
| E6 | Đèn sứa | 35 | 19 | 166 | 59 | 22 |
| E7 | Lọ đom đóm | 50 | 30 | 254 | 97 | 31 |
| E8 | Trạm phát cực quang | 75 | 45 | 377 | 125 | 24 |
| E9 | Bệ pha lê | 100 | 65 | 540 | 188 | 32 |
| E10 | Mô hình quỹ đạo | 140 | 90 | 746 | 254 | 38 |

**Phương pháp.** Bắt đầu từ hồ sơ mới, hoàn tất mở đầu và E2, sau đó hai lượt thắng Campaign và hai lượt thắng luyện mỗi ngày, chăm miễn phí và ngủ. Không cộng thưởng ba sao, không mua bằng tiền thật. Ở từng mốc thử mua đồ chơi sẵn có rồi mua món trang trí theo thứ tự. Mô phỏng thứ ba trừ tối đa 4 Drops mỗi ngày thử nếu đủ tiền ngoài quỹ, không thay đổi chỉ số dinh dưỡng. Số dư E2 ghi ngay trước khi bắt đầu chuỗi ngày. Thử cả xoay bốn môn và tập thiên sức mạnh.

**Kết quả.** Bộ kiểm tra gốc qua 11.985 kiểm tra. Sáu lịch chạy bổ sung cho ra cùng ngày tiến hoá ở từng mốc. Ở E10 lịch cơ sở có 746 Drops, 6 tinh thạch dư sau 364 đơn vị. Mua 4 đồ chơi và 8 trang trí hết 492, còn 254. Ở nhánh chi tiêu nhiều, 356 Drops dành cho khoản chi khác, đủ mua 4 đồ chơi và 7 trang trí, còn 38. Món 140 được hoãn. Có thời điểm ví về 0 ở E5, nên giữ táo và phục hồi miễn phí, không đặt yêu cầu mua trang trí vào nhiệm vụ.

**Giới hạn.** Đây là kiểm tra số dư bằng hàm chi tiêu hiện hành trên bản sao tạm của bài kiểm tra. Chưa có đồ trang trí mới trong Unity. Không suy ra 90 ngày là thời gian trung bình ngoài đời hay mọi người đều dư tiền. Nếu ăn món đắt, chơi ít, bỏ ngày, thất bại hoặc chủ động chi phần dự trữ ở luồng cũ, kết quả sẽ khác.

Chạy lại từ gốc repo bằng `sh Tools/Tests/PetCampaign.sh` và `python3 PLANS/pet-life/monetization/check_wallet.py`. [Mã thử](monetization/check_wallet.py) sử dụng Mono và lưu ở thư mục tạm. [CSV](monetization/wallet.csv) có 54 điểm đo, mã 0/1/2 theo thứ tự ba cột cuối.

## 5. Vị trí quảng cáo và luật xuất hiện

**Mặc định khi phát hành lần đầu** chỉ thử video tự nguyện nếu đủ điều kiện. Bản chưa gắn SDK có thể phát hành với gói trang trí trước. Chỉ người đã xác nhận 18+, đáp ứng yêu cầu consent và được phép xem theo bản phát hành mới thuộc nhóm thử ads. Không chạy quảng cáo mở ứng dụng, thoát ứng dụng, tự chạy lúc quay lại từ nền hay cửa sổ toàn màn hình chồng lên quảng cáo khác.

| Vị trí đề xuất | Khi nào hợp lệ | Hạn mức ban đầu | Thoát hoặc lỗi |
|---|---|---|---|
| **Video thưởng** · Album → Studio → Mượn cảnh | Sau E2 và đủ 24 giờ thật kể từ lúc bắt đầu, đang ở màn hình tự chọn cảnh, bản xem trước đã chạy mượt | 1 video cho 10 phút sử dụng một cảnh. Tối đa 2 lượt hiển thị mỗi 24 giờ, cách 10 phút, không cộng dồn | Không tải được thì vẫn xem trước, chọn cảnh miễn phí hoặc quay lại. Nút mua không được thay thế vị trí nút đang chạm |
| **Video nghỉ ngơi** · Chỉ là phương án dự phòng | Thử riêng nếu Studio ít người dùng. Từ E5, một giấc thường còn trên 15 phút. Chỉ giảm 10 phút, không kết thúc giấc ngay | 1 lần mỗi giấc và mỗi 24 giờ, nằm trong hạn mức video chung. Không có ở giấc phục hồi | Ngủ tiếp vẫn đủ năng lượng. Nếu thời gian đã hết tự nhiên trong lúc xem, không tăng thêm ngày. Chưa mở trước khi thử tình huống này |
| **Banner** · Records → Hồ sơ tuần → Báo cáo tĩnh mới | Từ E3, tối thiểu 72 giờ, chủ động mở bản tổng kết không có nút thao tác sát quảng cáo. Tắt mặc định | Thử 1 lần hiển thị mỗi 24 giờ, không làm mới tự động. Một banner thích ứng ở vùng riêng phía dưới | Không đủ chiều cao, chưa tải, có hộp thoại mua hoặc đang xoay màn hình thì không hiện. Không đổi vị trí nút khi tải xong |
| **Xen kẽ** · Kết thúc buổi tập ba bài | Từ E3, đủ 72 giờ, phiên ít nhất 8 phút, đã hoàn tất 2 buổi trước. Chỉ tại khoảng nghỉ tự nhiên sau đã ghi thưởng và xem tổng kết buổi thứ 3 trở đi | Thử tối đa 1 lần mỗi 24 giờ. Bỏ qua nếu đã có video trong phiên, đã mở cửa hàng, vừa tiến hoá, đang hướng dẫn, hoặc chuẩn bị xem CTA khác | Không tải sẵn thì bỏ luôn. Không hiện trễ sau khi về Home. Khôi phục đúng âm thanh, trạng thái và chạm. Không bật khi người chơi đang bấm Next hay Retry |

**Luật triển khai**

- Cấm banner trong Home, Campaign, các bài tập, khu chăm sóc, Album, màn thắng, trên giường, cạnh vùng kéo/vuốt, cạnh nút Back/Next, trong ảnh xuất hoặc trang mua. Báo cáo tuần là màn mới có khoảng trống cố định ngay khi mở, chiều cao theo safe area của thiết bị. Nếu không làm màn này thì bỏ banner. Xem [hướng dẫn bố trí banner AdMob](https://support.google.com/admob/answer/6275345?hl=en).
- Không hiện quảng cáo toàn màn sau mỗi phòng. Chỉ thử ở điểm kết thúc được người chơi nhận biết rõ, ngoài luồng qua màn liên tục. Tránh chặn nội dung người dùng vừa chọn. Đối chiếu [quy định quảng cáo gây gián đoạn trên Play](https://support.google.com/googleplay/android-developer/answer/9857753?hl=en) và [quy tắc quảng cáo xen kẽ AdMob](https://support.google.com/admob/answer/6201362?hl=en) trước khi duyệt vị trí.
- Không trộn banner và interstitial trong cùng nhóm thử đầu tiên. Khi cùng có mặt sau thử nghiệm, không bao giờ hiện hai vị trí cùng lúc. Không dự trữ quảng cáo để bù vào phiên khác. Không giảm chất lượng bản miễn phí khi không có mạng hoặc từ chối.
- Nút tiếng Anh đề xuất gồm **Watch 1 ad · Use this scene for 10 min**, **Keep free scene**, **Own this set · [local price]**. Người chơi chọn rõ trước khi video chạy. Không thưởng vì click cài ứng dụng khác. Quà sử dụng trong game, không quy đổi, không chuyển nhượng. Xem [chính sách quảng cáo có thưởng](https://support.google.com/admob/answer/7313578?hl=en).
- Tính 10 phút từ lúc trở lại Studio sau khi đủ điều kiện nhận quà. Ghi thời điểm hết hạn trước khi mở cảnh, không thu hồi ảnh cũ. Nếu thoát sớm, quyết định cấp quà theo tín hiệu earned hợp lệ, không đoán từ thời lượng video. Nếu rút quyền, dừng các lần quảng cáo sau, vẫn tôn trọng phần thưởng đã kiếm được.

## 6. Cửa hàng, Remove Ads và thuê bao

Giá thử tại Mỹ bằng USD. Khi bán phải đọc giá và chu kỳ đã bản địa hoá từ cửa hàng. Màn xem thử luôn có nút đóng rõ. Khoá mua trùng, xử lý pending và khôi phục. Không gắn giá thật lên màn chiến thắng, bữa ăn hay lúc bé đang buồn.

| Mã sản phẩm đề nghị | Giá thử | Quyền lợi cụ thể | Điểm tiếp cận |
|---|---:|---|---|
| `pet.studio.firstlight` | $1.99 một lần | Một cảnh bình minh, hai khung, một hoạt cảnh in dấu lên kính. Vĩnh viễn trong Studio | Album, chủ động mở sau lần lưu ảnh đầu và qua điều kiện thời gian |
| `pet.studio.tide` | $3.99 một lần | Thuỷ cung phản ứng theo hình thể, một kiểu chào và khung đàn cá. Dùng cho hình thái đã mở | Studio, có bản xem trước trên pet đang nuôi |
| `pet.home.orbit` | $4.99 một lần, giai đoạn sau | Trang trí Home theo chủ đề quỹ đạo, đồ chơi vệ tinh, hiệu ứng chào. Tăng cảm xúc bằng đồ chơi miễn phí tương đương | Tủ trang trí. Chỉ làm khi người chơi thực sự dùng cảnh Studio thường xuyên |
| `pet.adfree.permanent` | $2.99 một lần | Bỏ vĩnh viễn banner và xen kẽ của Pet Life. Video thưởng vẫn tự chọn, cho phép ẩn đề nghị video | Chỉ chào bán khi chính người mua đủ điều kiện, đã gặp quảng cáo bắt buộc thật và chưa có quyền tương đương. Có nút khôi phục kể cả khi ngừng bán |
| `pet.studio.club.monthly` | $3.99/tháng | Thư viện cảnh Club thay đổi hàng tháng, 2 động tác mới, bộ bố cục ảnh, bỏ banner và xen kẽ khi còn hạn | Chỉ đề xuất cho người lớn chủ động mở Studio. Hoãn đến khi có dữ liệu quay lại và đủ nội dung |

**Remove Ads.** Dùng câu rõ nghĩa *Remove banners and interstitials forever. Rewarded videos stay optional.* Không bán nếu chỉ có video tự nguyện hoặc đã tắt quảng cáo ở bản đó. Người đã mua quyền vĩnh viễn vẫn giữ sau khi huỷ Club. Nếu sau này bỏ toàn bộ quảng cáo bắt buộc, giữ quyền này và tặng khung nhà sáng lập cho người mua cũ. Không đưa quảng cáo vào chỉ để bán quyền tắt.

**Studio Club.** Tối thiểu mỗi tháng một bối cảnh tương tác, hai động tác có biến thể theo 12 dòng, một bố cục ảnh mới. Thư viện khác với gói bán lẻ, cho xem nội dung kỳ hiện tại. Có 2 kỳ hoàn chỉnh và kế hoạch kỳ 3 trước khi mở. Không dùng quà một lần để biện minh cho tự gia hạn. Mục tiêu là người chơi thấy giá trị mới ở tháng tiếp theo. Ví dụ tháng đầu là Đài thiên văn, tháng hai là Vườn nấm phát quang, tháng ba là Ga bão điện.

- Hiện giá theo kỳ, tự gia hạn, nút quản lý/huỷ, điều khoản, quyền riêng tư, khôi phục. Không bật dùng thử tự gia hạn ở đợt đầu. Quyền thành viên còn hiệu lực tới hết kỳ được thanh toán, kể cả đã tắt gia hạn, trừ hoàn tiền hoặc thu hồi từ cửa hàng.
- Hết hạn sẽ chuyển cảnh Club đang dùng về cảnh miễn phí. Giữ ảnh đã lưu, toàn bộ hồ sơ, thành tích, đồ mua lẻ và trạng thái Remove Ads vĩnh viễn. Nếu đã có Remove Ads, hiện rõ phần trùng trước khi mua Club. Khi Club đang có hiệu lực, không chào bán Remove Ads.
- Nếu khối lượng làm nội dung vượt khả năng hoặc số người dùng không đủ, bán theo bộ vĩnh viễn. Chưa làm gói năm, vé mùa hoặc loại tiền cao cấp.
- Ưu tiên Google Play Billing và StoreKit cho nội dung số. Kiểm tra [thanh toán Google Play](https://support.google.com/googleplay/android-developer/answer/9858738?hl=en), [giá trị thuê bao liên tục của Google](https://support.google.com/googleplay/android-developer/answer/9900533?hl=en) và [Apple mục 3.1.1, 3.1.2](https://developer.apple.com/app-store/review/guidelines/).

## 7. Các kịch bản để duyệt

| Tình huống | Những gì người chơi thấy | Trạng thái phải giữ |
|---|---|---|
| Mở game lần đầu, chưa xác định tuổi | Chọn tuổi trung lập → intro → ba phòng kính → chăm → E1 → C04 và luyện → E2 | Chưa gửi event marketing, chưa khởi tạo quảng cáo. Không đưa gói tân thủ vào khoảnh khắc lột xác |
| Trẻ 11 tuổi chơi đến ngày 7 | Hồ sơ tuần, mốc đã đạt, khung bằng Drops và ảnh không watermark. Không có nút yêu cầu nhờ bố mẹ mua | Chơi offline đầy đủ, không SDK quảng cáo hoặc analytics. Nếu bản phát hành hỗ trợ, phụ huynh tự vào khu riêng và qua cổng xác thực |
| Người lớn đã đủ điều kiện, ngày 3 | Mở Album → Thuỷ cung → xem trước miễn phí. Chọn quay lại, mượn 10 phút hoặc sở hữu vĩnh viễn | Không tự phát video. Khi nhận earned thì mở đúng cảnh một lần. Xem xong không đẩy thêm hộp thoại bán hàng |
| Người lớn chọn xem nhưng không có quảng cáo | Thông báo nhẹ *No video available. Keep playing.* Giữ cảnh miễn phí và có thể quay lại sau | Không mất tiền, không trừ lượt vì request lỗi. Không thay nút bằng nút mua trong khi người chơi đang chạm |
| Người chơi không đủ năng lượng, pet bẩn hoặc bị ký sinh | Chỉ đường tới bữa ăn, nắng, giấc ngủ, tắm hoặc viên thuốc miễn phí nếu có | Không báo giá hồi phục. Trở lại đúng hoạt động đang làm. Không bán lần hồi sinh hoặc tinh thạch còn thiếu |
| Người mua gói Tide dùng máy mới | Settings → Restore purchases → gói được mở lại trong cùng hệ sinh thái store | Khôi phục hàng số theo giao dịch. Dữ liệu cá thể cần bản sao lưu riêng. Mất tiến trình không được coi là mất quyền mua |
| Khách đã mua Remove Ads đăng ký rồi huỷ Club | Cảnh Club dùng tới hết kỳ, giữ ảnh, gói mua lẻ và quyền tắt quảng cáo vĩnh viễn | Kiểm tra cả hoàn tiền, mất mạng, billing retry, grace period và đổi tài khoản |
| Người chơi quay lại sau nhiều tuần | Chăm phục hồi như cũ, mở tiếp hồ sơ tuần đang làm. Có thể nhận ảnh lần đầu ở mốc đã đạt | Không gọi quảng cáo trên màn khôi phục, không mất chuỗi, không thu phí để lấy lại bé |

## 8. Mô phỏng tài chính

**Đây là giả định để so sánh quyết định, không phải số liệu của game đang phát hành.** Chưa lấy eCPM của Alien Pet hay lượt tải Google Play làm DAU Pet Life. Những mức chi phí dưới đây là biến minh hoạ. Cần thay riêng theo thị trường, hệ điều hành và bản phát hành. Xem [bảng tính offline](monetization/review.html#money) và [công thức đang chạy](monetization/model.js).

### Cùng 10.000 DAU, 30 ngày

DAU là số người hoạt động bình quân ngày, MAU là người hoạt động trong 30 ngày. Tất cả giá và thu nhập dưới đây theo USD. Cửa hàng đủ điều kiện gồm tài khoản người lớn có thể mua, cộng giao dịch qua khu phụ huynh nếu sản phẩm và thị trường cho phép. Không dùng lượt vào của trẻ làm người mua tiềm năng.

| Biến đầu vào | Thận trọng | Cơ sở | Thuận lợi |
|---|---:|---:|---:|
| DAU / MAU | 20% | 25% | 32% |
| DAU đã qua điều kiện hiện quảng cáo | 10% | 25% | 45% |
| MAU đủ điều kiện mua tại cửa hàng | 15% | 30% | 45% |
| Video do người chơi chọn mỗi ngày trên mỗi DAU hợp lệ | 0,18 | 0,38 | 0,65 |
| Tỷ lệ video hiện được sau chọn | 60% | 82% | 90% |
| eCPM video đã hiện | $3 | $7 | $12 |
| Tỷ lệ người mua gói trang trí / MAU hợp lệ | 0,35% | 1% | 2% |
| Chi tháng trung bình mỗi người mua trang trí | $2.19 | $2.69 | $3.49 |
| Phí cửa hàng giả định / hoàn tiền | 30% / 4% | 15% / 2% | 15% / 2% |
| **Thu gói mua lẻ sau phí** | **$38.63** | **$268.89** | **$817.64** |
| **Thu video tự chọn** | **$9.72** | **$163.59** | **$947.70** |
| **Phương án đề xuất, thu về 30 ngày** | **$48.35** | **$432.48** | **$1,765.34** |
| Còn sau $250 chi phí vận hành minh hoạ, chưa mua quảng cáo thu hút người chơi | −$201.65 | +$182.48 | +$1,515.34 |

Giả định phí cần đối chiếu từng tài khoản, loại sản phẩm và thị trường theo [biểu phí Google Play](https://support.google.com/googleplay/android-developer/answer/112622?hl=en) và [chương trình Small Business của Apple](https://developer.apple.com/app-store/small-business-program/). Không mặc định tài khoản đang hưởng 15%. Chưa bao gồm thuế, lương hoặc chi phí khác chưa nhập.

### Giải thích kịch bản cơ sở

- 10.000 DAU / 25% = 40.000 MAU. 12.000 MAU có thể mua, 120 người mua × $2.69 = $322.80 trước phí. Trừ hoàn tiền 2% rồi phí 15% còn $268.89.
- 2.500 DAU đủ điều kiện xem × 0,38 lượt chủ động × 82% hiển thị × 30 ngày = 23.370 lượt hiện. Nhân eCPM $7 / 1.000 cho ra $163.59. eCPM của mạng quảng cáo được tính sau phần chia mạng. Không trừ phí store thêm lần nữa.
- Tổng $432.48 tương ứng **$0.00144 trên mỗi DAU mỗi ngày**. Giữ nguyên mọi tỷ lệ thì cần khoảng 5.781 DAU để bù đúng $250 chi phí đã nhập. Nếu thêm $300 chi phí mua người chơi, số dư còn **−$117.52**. Đây chưa phải phép tính hoàn vốn theo lượt cài.
- **Rủi ro lớn nhất là tỷ lệ đủ điều kiện.** Nếu bản phát hành có 0% DAU xem quảng cáo và chỉ 5% MAU có thể mua, cùng giá và chuyển đổi cơ sở thì còn $44.82/tháng. Khi đó ưu tiên thử bộ nội dung gia đình mua trọn gói qua khu người lớn. Không mở theo dõi trẻ để cứu chỉ số.
- Do gói lẻ mua vĩnh viễn, không được mặc định cùng 120 khách lại mua cùng món tháng sau. Ví dụ nếu chỉ có 30 khách mới mua và không ai mua bộ thứ hai, IAP ròng chỉ còn $67.22. Giữ quảng cáo cũ, tổng $230.81. Đo riêng khách lần đầu và khách mua bộ tiếp theo.

### Nếu mở thêm từng kênh

| Cấu hình ở mức cơ sở | Ads | Store sau phí | Thu về | Sau chi phí nhập |
|---|---:|---:|---:|---:|
| 01 · Hai gói mua lẻ | $0 | $268.89 | $268.89 | +$18.89 |
| **02 · Thêm video tự chọn** | **$163.59** | **$268.89** | **$432.48** | **+$182.48** |
| 03 · Thêm banner, xen kẽ, Remove Ads | $198.75 | $281.71 | $480.46 | +$230.46 |
| 04 · Thêm Studio Club | $198.75 | $394.41 | $593.16 | −$256.84 |

Từng cột làm tròn độc lập. Phương án 03 và 04 mô tả trạng thái về sau, không gộp các thử nghiệm khi đo nguyên nhân.

| Kênh | Đầu vào cơ sở cho 30 ngày | Số tiền tăng riêng | Quyết định |
|---|---|---:|---|
| Banner | 2.450 DAU sau khi loại 2% miễn, 0,22 cơ hội/ngày, hiện 80%, eCPM $0.40 | $5.17 | Nếu làm mất khoảng 1,18% tổng hoạt động có cùng giá trị, khoản này hết lợi ích. Ưu tiên bỏ |
| Xen kẽ | Cùng tệp, 0,12 cơ hội/ngày, hiện 85%, eCPM $4 | $29.99 | Chỉ thử ở kết thúc cả buổi, kiểm tra lượt quay lại và số bài hôm sau |
| Remove Ads | Ước tính 35% tệp 9.800 còn gặp quảng cáo bắt buộc, 0,15% trong số đó mua × $2.99 | $12.81 | Khoảng 5 giao dịch mới. Khi hết quảng cáo bắt buộc, không phát sinh giao dịch mới |
| Studio Club | 0,35% của 12.000 MAU hợp lệ = 42 kỳ × $3.99 × 0,98 × 0,85 | $139.59 | Trừ khoảng $26.89 IAP bị thay thế và $600 sản xuất, giảm khoảng $487.30 so với 03 |

Điểm hoà vốn Club tại quy mô và giả định cơ sở là **189 kỳ trả phí/tháng**, khoảng 1,58% tệp có thể mua. Công thức là làm tròn lên của ($600 + $26.89) / ($3.99 × 0,98 × 0,85). Đó là số kỳ thu thành công, gồm kỳ mới và gia hạn. Nếu tăng quy mô, phần doanh số mất và chi phí cũng có thể đổi. Chỉ mở khi dự kiến có biên an toàn và hai tháng nội dung đã làm xong.

**Đọc mô hình đúng cách.** Tỷ lệ miễn quảng cáo là bình quân tháng gồm người có quyền cũ và thành viên còn hạn. Cần thay đổi nó khi số người giữ quyền tăng. Công cụ giới hạn số người có thể mua Remove Ads bởi tệp mua, lượng tiếp xúc và số lượt hiển thị. Tỷ lệ đó chỉ là xấp xỉ khi chưa biết giao nhau giữa hai tệp. Club tính phần doanh số mua lẻ giảm 10% ở kịch bản mẫu. Các khoản mua được cộng theo giao dịch, không cộng các nhóm khách để tuyên bố tổng số người mua duy nhất.

### Khi nào chi tiền kéo người chơi?

Nhóm người cài mới cùng ngày, quốc gia, nền tảng và nguồn. So thu ads thực nhận cộng IAP sau hoàn tiền và phí, trừ chi phí biến đổi phục vụ nhóm, chia cho số lượt cài mới của chính nhóm ấy. Theo dõi đến D7, D30, D60, D90. Tách mua mới, gia hạn, cài lại và người tự tìm đến. Không ghép doanh thu toàn game với số lượt cài riêng từ quảng cáo. Khi chỉ có số liệu tổng hợp hoặc thiên lệch do đồng ý, báo rõ phạm vi và khoảng bất định.

Ví dụ giả định 1.000 lượt cài tốn $80. Đến D90, quảng cáo về $38 và store ròng $55, chi phí phục vụ $8. Giá trị ròng mỗi lượt cài là $0.085, còn $5 trước chi phí cố định. Nếu cần biên an toàn 20% trên giá trị đó, CPI mục tiêu tối đa $0.068. Với CPI $0.08 thì chưa nên tăng ngân sách. Không dùng số liệu này để thay đổi chiến dịch thật.

## 9. Quyền riêng tư, gia đình và phát hành

Đối tượng 9–15 từng áp dụng cho Escape Puzzle. Cần đánh giá lại đối tượng thực tế của Pet Life theo thiết kế, hình ảnh, kênh marketing và từng store. Việc người chơi chọn một nhóm tuổi không tự chứng minh app đủ điều kiện dùng SDK. Phương án dưới đây chủ động bảo thủ cho đợt thử.

| Hồ sơ | Quảng cáo | Mua hàng | Đo lường |
|---|---|---|---|
| Chưa chọn, từ chối khai tuổi, lưu lỗi, mất trạng thái quyền | Tắt, không tải trước | Chỉ khôi phục/quản lý qua khu người lớn khi được phép | Không analytics, không định danh quảng cáo |
| Dưới 13 và 13–17 | Tắt toàn bộ định dạng, kể cả video thưởng | Không bán trong luồng trẻ. Khu phụ huynh độc lập nếu phiên bản, nền tảng và pháp luật cho phép | Không Firebase Analytics, Tenjin hoặc theo dõi quảng cáo |
| 18+ chưa đủ điều kiện hiển thị hoặc từ chối yêu cầu quảng cáo | Tắt, giữ nguyên tính năng miễn phí | Tự mua bằng store và khôi phục được | Quyền analytics tách riêng, mặc định tắt |
| 18+ đủ điều kiện | Thử quảng cáo theo cờ vùng và giới hạn ở mục 5 | Giá rõ trước xác nhận, không ép mua | Chỉ đo khi đủ điều kiện và có quyền tương ứng. Đợt đầu không dùng IDFA, GAID, Tenjin hay đối sánh xác suất |
| Bản hướng riêng đến trẻ hoặc Apple Kids Category | Phương án đề nghị tắt quảng cáo trên toàn bản, bỏ SDK bên thứ ba không phù hợp khỏi bản build | Chỉ khu vực người lớn được phép sau cổng phụ huynh | Không dùng analytics bên thứ ba trên bản này |

**Lỗi có thể xảy ra nếu lấy lại code cũ.** [Pet Life](../../Studies/PetLife/Assets/LifeGame.cs) lưu 1 = dưới 13, 2 = 13–17, 3 = 18+, **4 = không nói**. [Escape Puzzle](../../Assets/_Game/Venom/Runtime/Shop/COghePrivacy.cs) lưu 3 = 16–17, **4 = người lớn**. Phải ánh xạ theo tên và phiên bản nguồn. Không ép kiểu số, không mang consent cũ sang app mới, không dùng việc qua cổng phụ huynh để đổi tuổi hồ sơ. Khi không biết phiên bản, mặc định khoá SDK.

- Trước khi bật bất kỳ kênh nào, cập nhật hai câu đang hứa không quảng cáo, chính sách riêng tư, thông tin đối tượng, Data safety, Contains ads, App Privacy, danh sách SDK và nội dung mua. Xác minh hành vi khi lạnh máy, mất mạng, chuyển người dùng, đổi tuổi và rút quyền.
- Google Play quy định riêng đối với ứng dụng có trẻ trong đối tượng, màn chọn tuổi trung lập, SDK và cách hiển thị quảng cáo. Nếu dự định thay đổi ngoài kế hoạch để phục vụ trẻ, phải đánh giá lại toàn bộ theo [Google Play Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en). Với thị trường Mỹ kiểm tra việc phân loại dịch vụ và thu thập dữ liệu theo [FAQ COPPA của FTC](https://www.ftc.gov/business-guidance/resources/complying-coppa-frequently-asked-questions). Cổng phụ huynh cho cửa hàng không thay thế đồng ý hợp lệ về dữ liệu.
- Apple có yêu cầu riêng cho Kids Category, mua hàng, quảng cáo phù hợp độ tuổi và báo cáo quảng cáo không phù hợp. Đối chiếu [App Review Guidelines, mục 1.3, 2.5.18 và 3.1](https://developer.apple.com/app-store/review/guidelines/). Nếu bổ sung theo dõi liên ứng dụng phải đánh giá [ATT và định nghĩa tracking](https://developer.apple.com/support/user-privacy-and-data-use/) trước. Từ chối không được làm mất chức năng.
- Khi ứng dụng đã đủ điều kiện xử lý, cập nhật trạng thái quyền mỗi lần mở và kiểm tra `CanRequestAds()` theo [hướng dẫn UMP cho Unity](https://developers.google.com/admob/unity/privacy). Thêm chốt của chính sản phẩm trước khởi tạo. Không coi UMP là quyền Analytics, quyền theo dõi, xác nhận tuổi hoặc điều kiện duy nhất.
- Đây là yêu cầu kiểm thử và thiết kế sản phẩm. Trước khi phát hành cần rà soát pháp lý tại các thị trường thật và xác nhận từng SDK cùng phiên bản.

## 10. Kế hoạch kỹ thuật

| Hạng mục | Thay đổi dự kiến | Lỗi cần ngăn |
|---|---|---|
| Đóng gói | Tạo bản production từ [trình tạo dự án](../../Tools/build-pet-life.py), [dự án Unity nền](../../Tools/build-abyss-play.py) và [LifeBuild](../../Studies/PetLife/Assets/Editor/LifeBuild.cs). Xác định app ID ký thật, tạo AAB, bản iOS có store và thêm SDK vào nguồn sinh project | Hiện bản thử có ID `house.suri.coghe.petlife` và Android xuất APK. Không sửa tay thư mục sinh tạm, không dùng ID bản thử Slime, quảng cáo của Escape Puzzle, cờ QA hoặc nút Skip giả |
| Chính sách theo người dùng | Một hàm quyết định cho từng vị trí dựa trên bản phát hành, khu vực, tuổi, quyền, mốc, gameplay, quyền mua, mạng và hạn mức. Cờ tắt độc lập cho từng kênh. Mất cấu hình thì không mở quảng cáo | SDK tự chạy từ manifest, plist hoặc khi game ở nền. Thay đổi tuổi khi quảng cáo đã nạp. Chặn mọi callback cũ mở UI sau chuyển hồ sơ |
| Quyền mua | Sản phẩm vĩnh viễn và thuê bao qua store chính thức, xác minh giao dịch trước cấp. Ghi nhận mã giao dịch duy nhất, xử lý pending, restore, hoàn/thu hồi và gia hạn. Theo dõi thay đổi từ store trên hệ thống xác minh trước khi mở Club | Cộng trùng khi mở lại, mua pending được cấp, mất quyền vĩnh viễn khi hết Club. Xem [quy trình Play Billing](https://developer.android.com/google/play/billing/integrate) |
| Tiến độ và sao lưu | [PetArchive v14](../../Studies/PetLife/Assets/Model/PetArchive.cs) có giới hạn 16 KiB. Dùng schema mới có migration, tách tệp ảnh, biên nhận và quyền. Ghi cờ nhận quà nhỏ, giữ bản sao trước di trú. Làm thử luồng sao lưu/khôi phục cá thể riêng qua cơ chế hệ điều hành hoặc bản xuất cục bộ được bảo vệ | Store chỉ khôi phục quyền hàng số. Không hứa lấy lại gene, ảnh hay hồ sơ chỉ nhờ Restore purchases. Kiểm tra hồ sơ E10 đầy album, không ghi ảnh vào tệp tiến độ |
| Quà video | Trước khi hiện lưu mã phiên, cảnh, điều kiện và giới hạn. Callback earned ghi quyền dùng đúng một lần. Close chỉ khôi phục màn. Nếu cần kiểm tra từ server, đối chiếu mã ngẫu nhiên không mang dữ liệu cá nhân. Quà đã nhận vẫn dùng được sau khi ứng dụng đóng | Callback muộn, lặp, đóng trước earned, xoay app và gọi lại. Không gọi lại hàm thưởng màn chơi vì lượt cũ đã được ghi và xoá. Với ngủ phải gắn đúng giấc. Xem [rewarded trên Unity](https://developers.google.com/admob/unity/rewarded) |
| Hình ảnh và hiệu năng | Thử trước 3 cá thể E10 có sừng, xúc tu, mắt nổi cùng E0 và E1. Mở từng cảnh theo yêu cầu. Tái dùng điểm bám và cử động, giới hạn hiệu ứng phụ, không tăng hạt vật lý. Đóng Studio trả tài nguyên | Phụ kiện xuyên mắt, che mặt, giảm FPS khi xuất ảnh. Không để quảng cáo, cửa hàng hoặc phông chụp tạo tải khi chơi Glass House |
| Nguồn thu | Chọn một nguồn doanh thu quảng cáo cho mỗi lượt. Tách ước tính theo callback với số đã đối soát. Doanh thu store theo giao dịch xác minh sau hoàn trừ | Không cộng hai lần event tự động và thủ công, không ghi doanh thu khi chỉ request, bấm mua hoặc đóng video |

### Ma trận QA trước khi đưa người chơi thật vào

1. **Quyền riêng tư.** Hồ sơ 0–4, save cũ có số 4, người dưới tuổi vào lại từ nền, sai ngày, đồng ý rồi rút, UMP lỗi, app có/không mạng. Kiểm tra log và traffic thực, gồm lúc trước màn chọn tuổi. Không có yêu cầu SDK bị cấm hoặc bật lại sau thu hồi.
2. **Không mất pet.** E0, E1, E2, E9 và E10, mực đã pha, phần giữ cho tiến hoá, cài lại có và không có bản sao, mất điện lúc lưu, thiếu dung lượng, đổi phiên bản. Kiểm tra riêng việc phục hồi quyền và phục hồi cá thể.
3. **Cửa hàng.** Sandbox iOS và Google Play Internal với tài khoản test. Mua thành công, huỷ, xử lý chờ, ngắt mạng sau xác nhận, hai lần callback, khôi phục, hoàn tiền, hết hạn, gia hạn, đổi thiết bị. Không mua lần hai cùng SKU vĩnh viễn.
4. **Quảng cáo.** Chỉ ad unit thử nghiệm trên thiết bị QA. Lỗi tải, thoát sớm, hoàn tất, click rồi quay lại, đóng trước nhận quà, nền/foreground, đổi giờ, mất quyền trong khi tải. Từng thưởng chỉ cấp một lần và không làm mất thao tác vuốt, chạm, âm thanh hay điểm.
5. **Chi phí trải nghiệm.** So iPhone, Android tầm thấp và tablet với cùng cảnh E0/E10, 30 lần ra vào Studio. Kiểm tra RAM có tăng liên tục, p95 thời gian khung hình, giật khi nạp cảnh, safe area và bấm nhầm. Tắt riêng từng slot từ xa và kiểm tra mặc định tắt offline.

## 11. Đo thành công và quyết định tiếp tục

Chỉ thu event phân tích ở người lớn đã đồng ý. Dùng số liệu store tổng hợp, dữ liệu kiểm thử có giám sát và phản hồi tự nguyện phù hợp khi không có quyền đo. Không suy từ nhóm đồng ý ra toàn bộ trẻ em hoặc toàn bộ DAU. Không đưa ngày sinh, ảnh, gene, tên pet, ID quảng cáo hay nội dung nhập riêng tư vào log.

| Câu hỏi | Dữ liệu và mẫu số | Quyết định đề xuất |
|---|---|---|
| Pet có đáng để khoe? | `evolution_complete` → `album_open` → `portrait_saved`. Tính riêng ảnh chủ động và ảnh tự tạo. Theo dõi lần mở lại trong 7 ngày trên người đạt E2 | Trước khi làm nhiều cảnh, kỳ vọng ít nhất 15% người đã xem Studio chủ động lưu ảnh và ít nhất 10% quay lại trong 7 ngày. Xem thêm phản hồi định tính |
| Tính năng mới có tăng chơi lại? | `weekly_started`, `weekly_step`, `weekly_complete`, `training_set_complete`, lượt Campaign, tỷ lệ C03→E1→E2, D1/D7/D30 theo ngày cài | Không giảm tỷ lệ đạt E2, số buổi và D7. Kiểm tra người chơi trở lại sau khi xong chủ đề đầu |
| Video có đáng giữ? | `offer_visible` → `video_chosen` → `ad_impression` → `reward_granted` → `scene_used`. Tách không có quảng cáo, lỗi, thoát sớm | Thử đầu chỉ 1 vị trí. Không chấp nhận cấp trùng hoặc thiếu quà đã earned. Theo dõi doanh thu tổng và mua gói sau trải nghiệm |
| Gói nào có giá trị? | `pack_preview` → `purchase_start` → `purchase_verified` → `pack_used`. Đo hoàn tiền, số người dùng lại sau 7 ngày, mua gói thứ hai và doanh thu ròng trên người đủ điều kiện | Tách khách mới và khách quay lại. Bỏ hoặc sửa gói ít được dùng sau mua. Không đẩy thêm pop-up khi tỷ lệ mua thấp |
| Banner hoặc xen kẽ có làm mất khách? | Thu ròng D30 trên **tất cả người đủ điều kiện đã chia nhóm**, kể cả người không xem. So D1, D7, lượt chơi tiếp, rời sau hiện, báo quảng cáo, lỗi bấm nhầm | Tắt nếu chỉ tăng thu ads nhưng tổng thu hoặc giữ chân yếu đi. Không chọn người đã xem để so với người chưa xem |
| Club có tự nuôi được? | Kỳ mới, gia hạn 1 và 2, huỷ, hoàn tiền, số cảnh sử dụng mỗi kỳ, doanh thu gói lẻ bị thay thế | Theo giả định cơ sở cần tối thiểu 189 kỳ. Đề nghị chỉ mở rộng khi qua 230 kỳ tương đương mỗi tháng trong hai kỳ, có giá trị gia tăng và đủ nội dung |

**Thiết kế thử nghiệm.** Các ngưỡng trên là mục tiêu nội bộ tạm đặt. Chốt lại sau đợt đo nền. Chia ngẫu nhiên theo hồ sơ hợp lệ và giữ nhóm ổn định, phân tầng quốc gia, hệ điều hành và người chơi mới/cũ. Tách riêng nhóm đã mua. Không thử ads trên trẻ. Không chạy hai thay đổi giá và vị trí trên cùng nhóm trong một đợt.

- So A/B theo một chỉ số chính, ví dụ thu ròng 30 ngày trên người được chia nhóm. Chỉ mở rộng nếu phần tăng đủ bù chi phí trực tiếp và không phá ngưỡng bảo vệ. Đặt cảnh báo sớm khi D1 hoặc D7 giảm 1 điểm phần trăm, tỷ lệ tiếp tục chơi giảm tương đối 3%, thời gian khung p95 xấu đi trên 5%. Đây là cảnh báo điều tra, chưa phải kết luận thống kê.
- Ví dụ với D1 nền 25%, để nhận ra chênh 2 điểm phần trăm, kiểm định hai phía 5%, lực kiểm định 80%, xấp xỉ `2 × 0,25 × 0,75 × (1,96 + 0,84)² / 0,02²` cần khoảng 7.350 hồ sơ mỗi nhóm. Muốn phân biệt 1 điểm cần khoảng 29.400 mỗi nhóm. Đây là ví dụ retention. Đối với doanh thu lệch mạnh, cần đo phương sai riêng, tính lại cỡ mẫu và khoảng tin cậy.
- Khi ít mẫu, thử khả dụng có giám sát, ghi phản hồi và kéo dài thời gian. Không đủ bằng chứng thì giữ quảng cáo bắt buộc tắt. Sự cố sai tuổi, mất hồ sơ hoặc trừ tiền sai phải tắt kênh liên quan ngay.

## 12. Lộ trình và gói duyệt đề xuất

Ước lượng cho một nhóm nhỏ đã quen Unity, có người làm hoạt cảnh và QA. Mốc dưới đây là khối lượng kỹ thuật sơ bộ, chưa tính thời gian duyệt store, hoàn thiện pháp lý, làm thêm backend hoặc chờ đủ mẫu.

| Đợt | Công việc | Đủ điều kiện chuyển bước |
|---|---|---|
| 0 · 3–5 ngày công | Chốt định danh app, thị trường và tuổi. Xác minh dữ liệu, đường release, đường khôi phục, kiểm tra tiến trình và cấu hình mất mạng | Không còn nhập nhằng profile 4. Có bản baseline offline đối chiếu |
| 1 · 7–12 ngày công | Làm thử Hồ sơ tuần, cảnh Thuỷ cung, ảnh đôi, 3 biến thể động tác, tủ Drops. Chỉ dùng mục mua mô phỏng ghi rõ ở bản QA | Thử 5–8 người phù hợp, xem họ có tự tìm và lưu ảnh, có hiểu quà nào miễn phí. Không dùng nhóm nhỏ này để ngoại suy doanh thu |
| 2 · 10–15 ngày công | Hai gói lẻ, kiểm tra giao dịch, khôi phục và không mất pet. Chạy sandbox → nhóm nhỏ → bản giới hạn. Làm nội dung chính sách song song | Thử đủ tình huống mua, dùng lại, hoàn, chuyển máy. Có số liệu nền trước khi bật video |
| 3 · 5–8 ngày công | Cấu hình quảng cáo độc lập, quyền riêng tư, thử mượn phông. So nhóm 01 với 02 | Có bằng chứng tiền tăng, quà đúng, không ảnh hưởng chơi tiếp. Nếu không thì giữ 01 |
| 4 · Có điều kiện | Thử buổi tập ba bài và báo cáo tuần không quảng cáo trước. Sau đó thử riêng banner và xen kẽ với nhóm đối chứng. Mở Remove Ads khi quảng cáo bắt buộc đã có thật và ổn định | Chỉ giữ vị trí có lợi ích ròng, không phát sinh vấn đề tuổi, giữ chân hoặc UX |
| 5 · Sau ít nhất một chu kỳ D30 và có năng lực nội dung | Xác nhận nhu cầu Club, chuẩn bị hai kỳ, tính lại hoà vốn và thử gia hạn sandbox | Nếu thiếu quy mô, tiếp tục bán bộ lẻ và giữ mọi tính năng chơi miễn phí |

**Đề nghị chốt đợt đầu** gồm một hồ sơ tuần hoàn chỉnh, một phông Thuỷ cung dùng được trên E0–E10, tủ trang trí bằng Drops và bản xem thử trong Studio. Khi người chơi thực sự dùng lại, hoàn thiện hai gói lẻ rồi kiểm chứng video thưởng. Chưa phát triển thuê bao, chưa gắn banner hay xen kẽ vào bản chơi thường.
