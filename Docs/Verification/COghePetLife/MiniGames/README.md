# COghe · Bốn mini game từ lần tiến hoá đầu
17/12/2026 · [So sánh E1–E4](review.html) · [Luật luyện tập](../../../../PLANS/COGHE_PET_LIFE_GDD.md#mini-games--16-thử-thách-từ-e1) · [Kết quả](checks.txt)

## Thử trên Mac

- Mở `Builds/COghePetLife/COghe - Mini Games.command`. Đây là hồ sơ tạm. Trò chơi dùng cùng các bước tính tiến độ như sau khi COghe qua ba phòng kính, ăn, tắm, chơi bóng và tiến hoá lần đầu. Bắt đầu với 30 XP, 2 Drops, 0 tinh thạch và 78 năng lượng.
- Muốn trải nghiệm từ lúc gặp bé, mở `COghe - Fresh Start.command`. Sau E1, chạm **4 new games** để vào thẳng phần chọn trò. Cũng có thể chạm quà trống, chơi phòng 4 rồi chọn trò ở **Choose a drill**.
- Để nuôi lâu dài, chạy `COghe.app` bình thường. Các bài tập mới nằm ở **Train → Mini games**. Bảng màu của mỗi trò cho biết môn chính. Bốn vạch lần lượt là E1 đến E4, vạch vàng là bài đã qua. Chọn một trò để xem mục tiêu, điều kiện và điểm tốt nhất từng bài.
- Chọn **Classic** để chơi 31 bài gốc. Phòng chơi tự do **Play Lab** vẫn dùng hồ sơ riêng và không trả thưởng nuôi pet.

## Khi chơi

| Môn | Bài đầu | Bài sau | Tính phí khi |
|---|---|---|---|
| [Sức mạnh](../../../LevelDesign/COghe/PetSmashLab/README.md) | Nén rồi thả phá băng | Nổ lan, tăng lực, giáp | Thả một cú đủ lực lên cột còn gạch |
| [Linh hoạt](../../../LevelDesign/COghe/PetCandyVault/README.md) | Bật tới kẹo | Trống, kẹo di động, hai trống | Thả cú bật hợp lệ |
| [Sáng tạo](../../../LevelDesign/COghe/PetLivingBridge/README.md) | Uốn thân nối sao | Đổi hướng, né gai và chọn nhánh | Gắn thành công vào móc đầu tiên |
| [Sức bền](../../../LevelDesign/COghe/PetBubbleDive/README.md) | Lướt theo bóng khí | Thu mình, đổi làn theo luồng nước | Chạm bóng đầu tiên hoặc kéo ngang để bơi |

Mỗi lượt trừ 12 Năng lượng, 4 No và tối đa 3 Sạch. Restart giữa bài dùng cùng lượt. Thoát hẳn bài bằng Leave lesson sau khi đã bắt đầu sẽ kết thúc lượt đã trả phí. Điểm môn, Drops, tinh thạch, XP và kỷ lục được ghi khi nhận điểm phụ. Mỗi lần hoàn thành có thể đổi bố trí của lượt sau. Hạng và số lần qua bài Classic được lưu riêng.

## Phạm vi kiểm tra

Unity trên macOS, tự động ở khổ 430 × 932 và 768 × 1024. Các ảnh là khung hình trong Unity của các hồ sơ kiểm tra. Hình thái, ví và chỉ số có thể khác giữa các lượt. Ở phép thử đủ 16 bài, tiến trình được chuẩn bị trước mỗi kỳ. Phần chơi, nhận thưởng, tạm dừng và chơi lại dùng điều khiển trong game.

- Mỗi khổ chạy 3.072 lượt giải logic gồm 16 bài × 32 giá trị chọn biến thể × 6 bước thời gian tương ứng 13, 15, 30, 60, 90, 120 Hz. Một số biến thể dùng cùng bố trí. Đây là tần số mô phỏng, chưa đo FPS trên thiết bị thật.
- Qua cả 16 bài bằng cử chỉ, kiểm tra khi chưa mở bài, cạn thức ăn, quay lại sau chăm sóc, mất tiêu điểm, thử lại sau khi đã trừ năng lượng, ghi điểm, trả thưởng một lần, chơi lại và thoát. Kiểm tra sự kiện âm thanh trong chế độ tắt tiếng của bộ tự động.
- Hai đường lên E2 đã được chơi trong bản Unity. Một đường qua ba phòng, ăn, tắm, bóng, E1, trống, phòng 4, Smash Lab và nắng. Đường kia từ E1 qua Candy Vault, Living Bridge và nắng, phòng 4 còn nguyên để chơi sau.
- Kiểm tra mô hình lưu dữ liệu gồm 64 cặp bài ở buổi đầu, khôi phục phần thưởng dang dở, lỗi ghi và đọc hồ sơ v1–v6. Thử cả bốn bài trước E2 cần hai lần phơi nắng. Các mốc 5 và 10 phút là mục tiêu thiết kế, chưa có kết quả bấm giờ của người chơi mới.

## Chạy lại

Từ thư mục gốc trên Mac có Unity, Xcode và Mono.

```sh
sh Tools/Tests/PetLife.sh
sh Tools/Tests/PetGlassIntro.sh
sh Tools/Tests/PetTrainingEconomy.sh
sh Tools/Tests/PetGestures.sh
python3 -B Tools/build-pet-life.py
for test in mini-games intro intro-tablet arcade rhythm memories all
do
  bash Tools/Tests/PetPlayer.sh "$test"
done
```
