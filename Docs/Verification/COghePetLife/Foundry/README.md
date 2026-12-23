# Pet Life · Kho hình dạng · 22/12/2026

Bản thử riêng cho Pet Life. [Hồ sơ C21–30](../../../LevelDesign/COghe/PetFoundry/README.md) · [Cơ quan thực tế](../../../LevelDesign/COghe/PetFoundry/MECHANISMS.md) · [Vị trí booster](../../../LevelDesign/COghe/PetFoundry/EARLY.md) · [XP và save](../../../LevelDesign/COghe/PetFoundry/BALANCE.md)

Trên bản Campaign Lab, chọn **Home → Campaign**. Bấm **11–20 ›**, tiếp theo **21–30 ›** ở góc phải. Cả 30 phòng mở trên một bé E4 tạm thời có đủ 12 điểm Sáng tạo để thử đường phao ở C23. Chọn **Settings → Return to my pet** để quay về hồ sơ thật. Đóng hẳn game sẽ đặt lại phần thử.

## Hình chụp bản Unity trên Mac

| C03 · Thước ngắm | C21 · Dấu chìa | C24 · Nhựa bảo vệ | C29 · Mồi cá | C30 · Luồng hơi |
|---|---|---|---|---|
| ![Thước](C03.png) | ![In chìa](C21.png) | ![Giữ nêm](C24.png) | ![Lặn](C29.png) | ![Canh hơi](C30.png) |

## Tiến trình và thưởng

- [Số liệu từng phòng](results.csv) ghi sao, trợ lực nhặt được và XP thực nhận trên tuyến chính. Cột chơi lại tính từ giá lần đầu, được kiểm chứng riêng trong bộ PetCampaign.
- Trên bản Mac, một lượt từ bản đồ C01 đến C30 qua cả 30 phòng với đủ ba sao, 28 lần nhặt booster và 9.267 XP lần đầu. Không có lỗi nhận trùng hay cộng nhầm điểm Linh hoạt. Kịch bản chuẩn bị lại trạng thái chăm sóc và mốc tiến hoá giữa các phòng nên không thể suy ra số ngày chơi từ lượt này.
- Mở đầu có hình ảnh và âm thanh đi từ intro qua E1, C04 và E2. C03 nhận ba lượt Thước, tiêu dần về 0. Kiểm tra 18 đường nhặt C03–20 trên lượt chạy mới, thêm 72 đường từ bốn lượt trước.
- Kiểm tra mô hình gồm 13.284 kiểm tra Campaign, 9.258 kiểm tra mở đầu và 211.163 kiểm tra Pet Life. Gồm chuyển save, vé dở, chơi lại và giữ tiến độ cũ. Không dùng save cá nhân để chạy tự động.
- iOS đã xuất Unity và ký bản Release cho thiết bị thử nghiệm. Không có số đo tốc độ khung hình trên iPhone ở lượt này.

## Kiểm tra đường đi

Mỗi số ở ba cột cuối là số lần phóng của một đường giải tự động sau khi kiểm tra Retry. Các lượt này dùng thao tác kéo qua camera thật trong game. Mỗi lượt phải qua mọi chốt theo nhánh đã chọn, mở cửa và đưa đủ 32 hạt ra ngoài. Lượt 60 Hz yêu cầu đủ ba sao ở hạng chơi lại. Lượt 30 Hz vô hiệu hoá toàn bộ booster. Mỗi phòng còn có một bài đi lạc riêng. Tần số là bước mô phỏng trên macOS, không phải số FPS đo trên iPhone. Số lần phóng còn phụ thuộc góc đáp và có thể cao hơn số thao tác tối ưu.

| Phòng | Chốt | Chính 60 Hz | Không trợ lực 30 Hz | Nhánh phụ 60 Hz |
|---|---:|---:|---:|---:|
| C21 | 27 | 28 | 28 | 28 |
| C22 | 28 | 30 | 30 | 30 |
| C23 | 29 | 30 | 30 | 31 |
| C24 | 30 | 31 | 31 | – |
| C25 | 32 | 33 | 33 | 33 |
| C26 | 33 | 34 | 34 | – |
| C27 | 34 | 35 | 35 | – |
| C28 | 35 | 38 | 38 | – |
| C29 | 36 | 40 | 41 | – |
| C30 | 38 | 39 | 39 | 39 |

- C21 nâng bệ ổ khóa để đường phụ có khoảng trống bật trở lại. C29 dời các bệ chắn lối xuống nước, giãn đoạn ra khỏi toa và tách cao độ của hai chiều đi.
- C27 và C30 cần đọc nhịp hơi. Bộ điều khiển thử nghiệm canh khoảng trống trên đồng hồ trước khi bật. Khi rơi quá xa, đợi COghe bám yên để trở lại bệ trước. Camera nhìn trước một phần khoảng cách đến bệ, cố định khi đang ngắm.
- Thử lại trên Mac bằng lệnh sau khi dựng. Lượt kiểm tra ra mắt và lượt đi từ bản đồ dùng hồ sơ riêng. Bài bản đồ giả lập điều kiện chăm sóc và chỉ số trước mỗi phòng. Bài đi lạc thử các cú phóng lệch hướng, chưa bao phủ mọi hốc hay mọi góc ngắm.

~~~sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetCampaign.sh
bash Tools/Tests/PetGlassIntro.sh
bash Tools/Tests/PetLife.sh
bash Tools/Tests/LifeBoostRoutes.sh
bash Tools/Tests/PetPlayer.sh intro
bash Tools/Tests/PetPlayer.sh campaign
bash Tools/Tests/PetPlayer.sh foundry
python3 Tools/build-pet-life.py --ios --campaign-lab --ios-folder COghe-Foundry-iOS
~~~
