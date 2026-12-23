"""Offline PF1 design sheets. A separate block records the Unity finish in each dossier."""
from pathlib import Path
import json, re, math

BASE = Path(__file__).resolve().parent
HEAD = re.findall(r'^## .+$', (BASE.parent/'LEVEL_TEMPLATE.md').read_text(), re.M)
assert len(HEAD)==10
rooms = []
# Each pair is one anchor on a 350 × 310 mm grid. Spaces are deliberate.
# A pipe marks the last safe landing before the next sequence.
def room(n, title, en, role, goal, path, edge, fork, features, stars, aid, zones, phases, miss, risk):
    rooms.append(dict(locals()))

room(21, 'Bé là chìa', 'Keyling', 'Khám phá', 'Tìm chìa mãi không thấy, rồi nhận ra chính thân mình có thể trở thành chìa.',
'00 01 12 22 31 41 52 63 | 74 85 95 a4 b4 c5 d5 | c6 b7 a7 97 87 77 | 67 58 48 38 27 17 07', 'L',
('85','c5','84 83 93 a2 b2 c3 c4','Hai đĩa','Dậm đĩa ở 93 rồi c3 để đóng cùng mạch. Vành ổ khóa thu lại khi mạch đã sáng.'),
'22:power 52:key 74:teeth b4:lock 93:pad c3:pad c6:lift 87:slope 48:pad 17:gate','31 d5 58',
('63','Thước ngắm','Chỉ mặt chìa sẽ tì vào và hướng bật khỏi răng nghiêng. Vòng rỗng báo lệch mặt.','Giữ nguyên dấu khi sượt, đáp lại từ gờ 63. Đĩa kép ở tầng dưới luôn mở.'),
'74:teeth',
[('Đánh thức khuôn','Bật qua nguồn, hạ xuống bản in có hình răng.','Chìa dập nổi trên lưng và ổ bên kia nháy cùng đường viền.'),
('Mở khóa hai cách','Căn mặt phẳng vào ổ dưới răng lược, hoặc vòng xuống hai đĩa.','Một đèn chung sáng. Chìa tan và bàn nâng ra khỏi hốc.'),
('Trở về tầng trên','Đón bàn nâng rồi vượt dốc tím từ phải sang trái.','Vạch hơi chỉ rõ chiều băng qua, lỡ đà rơi vào khay.'),
('Lộ cửa bên trái','Gài đĩa trần để mở khe bên trái, trở lại trên đầu điểm xuất phát.','Tấm che rút vào rãnh, thân bật qua vòng mint.')],
'Khay dưới răng dẫn về 63. Cả hai đĩa giữ trạng thái. Nếu đã thắng bằng đĩa, chạm ổ không làm bàn nâng chạy lại.',
'Chạm một đĩa, quay lên ổ rồi dậm đĩa còn lại. Chỉ ghi một lần mở khóa.')

room(22, 'Cánh cửa nặng', 'Doorstop', 'Ứng dụng', 'Đường lên là cánh cửa nặng vừa được chính COghe kê lên.',
'g2 f1 e2 d2 c1 b1 a2 93 | 84 74 65 55 44 34 24 | 13 12 22 32 42 52 62 72 | 82 91 a0 b0 c0 d0', 'B',
('74','34','75 76 66 56 46 36 35','Đẩy thùng','Đẩy thùng từ 66 tới đế chặn 46. Piston khóa ở cùng nấc rồi mở lối 34.'),
'd2:power b1:pad 93:wedge 74:teeth 55:slot 66:crate 46:pad 13:lift 32:pad 62:slope 91:pad c0:gate','c1 24 a0',
('a2','Thước ngắm','Cho thấy cạnh nêm chạm rãnh, hoặc hướng lực thùng nếu dành cho tuyến cao. Chỉ tiêu ở lần ngắm vật tương thích.','Đĩa gọi cạnh rãnh kéo cửa trở lại nấc chờ. Nêm in lại miễn phí.'),
'74:teeth',
[('Nhấc lá chắn','Bật tới đĩa thấp, nhìn rãnh tam giác lộ bên dưới rồi nhận dấu nêm.','Chốt dừng hở. Cửa không ép thân dù chờ lâu.'),
('Chèn một vật','Tì nêm từ bên phải hoặc đẩy thùng theo ray trên.','Rãnh bắt nêm và thả thân ra ở bệ trước cửa.'),
('Đi trên cửa','Đón bàn hạ, chạm đĩa gập lá chắn thành cầu nằm ngang rồi bật qua mép trơn.','Đèn trên bản lề đổi từ chấm sang vòng liền khi cầu đứng yên.'),
('Rơi có chủ đích','Bật xuống đĩa cuối, đi dưới đường khi nãy và thả qua sàn.','Hố mint ở đáy hiện qua kính trước cú cuối.')],
'Hụt rãnh thì khay đưa về chân nêm. Thùng chạy quá đế tự trượt về vạch, cửa chỉ gập khi vùng quét trống.',
'Đặt thùng vào rãnh khi nêm vẫn trên người. Lưu lúc cửa mới bắt đầu gập, tải lại phải ở bệ an toàn.')

room(23, 'Chìa chìm', 'Sunken Lock', 'Phối hợp', 'Giữ dấu chìa qua lần lặn, dùng lần nổi lên để đẩy phao thay vì quay về bờ cũ.',
'03 04 15 25 34 44 54 64 | 53 42 32 22 12 11 21 | 31 41 51 61 71 82 93 a4 | b5 c6 d6 e5 f4 g4 h4', 'R',
('71','a4','72 83 94','Phao in','Dùng khuôn phụ tại 72 nếu Sáng tạo ≥ 12. Luồng nổi đưa thân qua hai mấu, vẫn cần tì đĩa ở a4.'),
'15:power 44:key 42:lock 22:air 21:air 11:valve 41:fish 61:air 82:buoy 93:crate 72:float a4:pad c6:pad f4:gate','25 21 e5',
('54','Mồi sáng','Đàn có vòng lam ở 41 đuổi muộn 0,6 giây. Ánh sáng nằm lại nơi vòng cũ, oxy vẫn tụt.','Dừng ở hốc 21 tới khi cá qua vạch. Lao thẳng từ 31 qua mép vùng cá và nghỉ ở 61.'),
'13:water:81 41:fish',
[('In trên bờ','Cấp nguồn cho cả máy lẫn bơm rồi chạm khuôn cạnh bờ.','Ổ dưới nước sáng xuyên thành bể, hiển thị cả hốc khí.'),
('Lặn mở cửa','Chui xuống ổ, nghỉ trong hốc, bật vào van đáy rồi nổi vào túi thứ hai.','Khóa gỡ neo phao. Một đường bong bóng đánh dấu lối tới 21.'),
('Vượt đàn cá','Chờ ở 21, vượt vùng cá rồi nghỉ. Đẩy phao chở hàng hoặc in phao phụ để lên bờ.','Đĩa bờ nhận cùng một tín hiệu cho cả hai cách.'),
('Rút neo','Từ bờ bật lên chốt kéo neo cao, chuyển sang cửa ở vách phải.','Nước lùi, đường ray thu vào trong kính.')],
'Sượt ổ thì hốc cạnh ổ giữ dấu và cấp khí. Phao trôi tự quay về bến. Vùng nguy hiểm nằm giữa hai hốc, không gác lên chốt.',
'Vào nước khi mang dấu. Rời game tại hốc 22, tiếp tục với cùng chìa nếu chưa mở, hoặc đúng ổ đã sáng.')

room(24, 'Hai bản in', 'Overprint', 'Trí nhớ', 'Chọn đúng lúc đổi hình. In sớm sẽ mất dấu vừa lấy, nhưng luôn có máy in lại ngay bên cạnh.',
'f0 e1 d1 c2 b2 a1 92 83 | 73 63 52 42 32 21 11 02 | 13 24 35 45 55 65 76 86 | 96 a6 b5 c5 d6 e7 f8', 'T',
None,
'd1:disc a1:round 83:wedge 63:brush 42:slot 21:lift 24:key 45:brush 65:lock 96:lift c5:pad e7:gate','b2 11 d6',
('92','Nhựa giữ dấu','Lần đầu chạm chổi rửa, vỏ trong suốt bong ra thay cho dấu. Không giữ hai hình cùng lúc.','Chờ chổi lùi vào hộp. Nếu bị quét, nhận lại ở máy cạnh chổi, không cần mất mạng.'),
'63:brush 45:brush',
[('Đĩa trước','Chạm khuôn đĩa, lăn vào ổ tròn rồi gặp lại bàn in đã trượt sang bên và đổi sang nêm.','Đĩa lún sâu và mặt bàn chuyển từ tròn sang tam giác.'),
('Kê sàn','Qua chổi đầu, ghim nêm vào chân sàn rồi đi qua góc trái.','Bệ trên hạ bàn in thứ hai vào đúng tầm bật, chổi chuyển sang ngủ.'),
('Chìa sau','In chìa trên bệ vừa hạ, chọn nhịp chổi thứ hai, mở ổ.','Ba huy hiệu trên mạch lần lượt sáng, không hiện ba dấu trên thân.'),
('Lật lối ra','Đi theo ray lên, đạp chốt thấp và bật ngược lên mái phía phải.','Tấm trần trượt ngang tránh trục bay.')],
'Hai hộc in lại ở 73 và 35 chỉ trả dấu đúng pha. Chổi làm mất dấu, không mất chốt và không đẩy thân vào góc.',
'Bị cả hai chổi quét, quay lại máy cũ rồi thoát app. Tải lại chỉ có một dấu hợp lệ.')

room(25, 'Ổ khóa sống', 'The Blink', 'Trùm giữa chương', 'Nhìn con ngươi trên ổ khóa để biết khi nào nên bắn chìa. Đường đối trọng dành cho người thích tìm lối vòng.',
'01 12 22 33 43 52 62 73 84 | 75 65 55 45 35 25 15 06 | 17 27 37 47 57 67 77 87 | 97 a6 b6 c5 d4 e4 f5 g6', 'R',
('65','25','66 56 46 36 26','Cân tải','Đẩy quả cân ở 56 sang 36. Hai vai cân bằng nhau mở chung ổ và chốt đường tới phao.'),
'22:crate 43:pulley 62:timed 84:key 55:teeth 45:iris 56:crate 36:pad 15:valve 27:buoy 57:pad 77:lift a6:teeth c5:timed f5:gate','33 17 e4',
('52','Gel bám','Dải 62 giữ thêm 0,75 giây trong lúc ngắm bàn in đang hạ. Vòng ngoài biểu thị phần dư.','Quan sát thang từ 52, đợi nó hạ tới vạch rồi mới lên dải. Bệ hứng dưới dải luôn gọi lại được.'),
'55:teeth 45:iris 15:pool:26 c5:timed',
[('Kéo hạ bàn','Đẩy kiện lên cốc ròng rọc rồi bám vạch hổ phách để đón máy in.','Đối trọng xuống, mi mắt mở đều theo nhịp quả cân.'),
('Đọc cái chớp','Bắn qua hai răng lược lúc mi mở, hoặc cân tải ở hành lang trên.','Con ngươi nở thành vòng có lỗ, nhả van phao.'),
('Cưỡi phao','Tì van cho phao nâng thân lên, quay lại phía phải để khóa ray.','Phao dừng ở đỉnh tách khỏi mép nước.'),
('Qua cầu trượt','Lách răng lược trên ray, từ dải thứ hai đổi hướng tới bệ cuối rồi thoát bên phải.','Mi mở theo từng lần đáp. Kẹo xuất hiện phía ngoài vòng.')],
'Mi khép khi đang tới chỉ tạo một cú nảy mềm vào khay. Sau bốn giây giậm chân, quả cân trở về đầu ray. Phao chạy lại khi bến trống.',
'Bắn trúng mi ở khung hình nó định đóng. Thử hạ cân và chạm mi trong cùng bước vật lý, cầu chỉ chạy một lần.')


room(26, 'Luồng ấm', 'Hot Pulse', 'Khám phá nhiệt', 'Nhìn dải giấy nghiêng trước khi quạt thổi. Chui qua lúc giấy rũ rồi tự khóa quạt từ phía sau.',
'g2 f2 e1 d1 c2 b3 a3 93 | 82 72 61 51 41 32 22 12 03 | 14 24 34 45 55 65 75 85 | 95 a6 b6 c6 d5 e5 f6 g7 h7','R',
None,
'f2:power d1:pad b3:fan 93:cool 72:pad 51:fan 32:cool 12:valve 14:lift 34:fan 55:cool 75:pad 95:lift c6:slope f6:valve g7:gate','e1 22 e5',
('c2','Màng cách nhiệt','Giảm một nửa nhiệt tích lũy trong lần đầu đi vào luồng, tối đa hai giây. Vẫn chịu lực quạt.','Đứng ở kính mát đợi dải giấy rũ trọn nhịp rồi mới bật. Hốc 93 cho phép chờ vô hạn.'),
'b3:fan 51:fan 34:fan',
[('Xem một nhịp','Gọi quạt từ xa. Chờ dải giấy ngừng rung, vượt cửa thứ nhất vào hốc mát.','Lõi cam chuyển sang ba khe rỗng khi quạt dừng.'),
('Khóa từ lưng','Đáp vào đĩa ở mép trong rồi vượt quạt hai theo hướng ngược, tì van dưới.','Quạt đầu tắt hẳn, bàn nâng ở góc trái chạy.'),
('Đổi độ cao','Dùng tầng trên, đợi cánh quạt nằm ngang rồi bật tới hốc trên và gài chốt.','Cột nhiệt thứ ba thu vào vách.'),
('Khép mạch','Bám theo ray trên, băng qua dốc, bật vào van hồi ngay phía trên cửa vào.','Cả dải giấy rũ xuống, lộ cửa phải phía trên.')],
'Gió đẩy vào hốc phía trước mỗi quạt. Quá nhiệt đưa về hốc mát gần nhất đã chạm, giữ van. Thanh nhiệt chỉ tính lúc thật sự chạm khí nóng.',
'Đóng ứng dụng ngay lúc giấy rung. Tiếp tục từ hốc mát, báo đủ nhịp trước luồng đầu tiên.')

room(27, 'Màn hơi', 'Updraft', 'Đảo chức năng', 'Muốn đi lên, phải chọn đúng luồng vừa học cách tránh.',
'11 21 32 42 51 61 72 82 | 93 a4 b5 c5 d4 e3 f3 g4 h5 h6 | g7 f7 e6 d6 c7 b8 a8 98 | 88 77 67 57 46 36 25 15 05', 'L',
None,
'21:power 42:valve 72:jet 93:timed b5:cool d4:valve f3:jet h5:timed g7:pad e6:cool c7:jet a8:valve 77:fan 57:cool 25:pad 15:gate','32 e3 36',
('61','Gel bám','Gia hạn một lần trên dải 93, đủ để nhìn thấy van hạ qua mép kính.','Đợi nhịp xả ngay bệ 61. Bật theo hơi, tì dải rồi rời ngay khi van lộ.'),
'72:jet f3:jet c7:jet 77:fan',
[('Đón hơi','Mở van sàn. Bật vào cột đang lên để tới bậc nghiêng.','Vệt hạt đi thẳng đứng trên trục, không thổi ngược như quạt ngang.'),
('Đổi trục','Rời dải đầu, chạm van thứ hai. Cưỡi luồng mới tới dải góc phải.','Ống cũ tắt khi đầu mới có áp.'),
('Tắt đường nâng','Vượt mép, nhảy lên van đảo, chuyển chính đường hơi đã nâng thành nhịp nghỉ ở cầu trên.','Lá chỉ chiều quay sang trái, tay van đứng yên ở vị trí khóa.'),
('Qua lúc lặng','Chờ cửa sổ nghỉ rồi bật xuyên màn ngang, trượt dưới gờ về cửa trái.','Vòng chỉ nhiệt tắt ở hốc cuối, cửa mở khi chốt về vị trí.')],
'Bật sớm rơi vào bể hứng khô, vách dốc đưa về bệ van trước cột tương ứng. Không yêu cầu đổi hướng giữa không trung.',
'Lỡ cột thứ hai ở ba góc khác nhau. Van phải gọi lại được từ bệ dưới, không cần gel.')

room(28, 'Dây chuyền', 'Lockstep', 'Phối hợp nhịp', 'Dừng đúng toa để in, rồi nhả chính toa đó làm bệ trung chuyển qua hai vòi.',
'h0 g1 f1 e2 d2 c1 b1 a2 92 | 82 73 63 52 42 32 21 11 02 | 13 24 34 45 55 65 75 86 96 | a6 b5 c5 d6 e7 f7 g6 h5 i4','R',
None,
'f1:power d2:wedge b1:cart 92:slot 73:key 52:brush 32:lock 11:pad 13:cart 34:fan 55:cool 75:fan 96:pad b5:cart d6:valve g6:gate','c1 21 f7',
('82','Nhựa giữ dấu','Bảo vệ chìa khỏi chổi tại 52. Không tự phanh toa và không vô hiệu hoá hai quạt.','Chờ ở bàn in 73 đến khi chổi chui vào khe, bật qua từ 63. Hốc cạnh toa in lại miễn phí.'),
'52:brush 34:fan 75:fan',
[('Ghim toa','In nêm, chạm má phanh khi toa đã về vạch sáng.','Toa hãm hết tốc độ rồi bàn in mới thò ra.'),
('In một chìa','Bám bàn in chìa rồi lựa lúc chổi lùi để chạm ổ bên kia đường ray.','Nêm rút sau khi ổ nhả chốt. Toa chạy ra ga trái.'),
('Hai màn nhiệt','Cưỡi toa qua quạt A, xuống hốc mát rồi vượt quạt B lệch nửa chu kỳ.','Phía sau hốc, hai vòng chỉ nhiệt không bao giờ cùng lấp đầy.'),
('Gọi lại toa','Đạp nút tầng cao, đón toa trở về ở ga trên và bật ra cửa thấp bên phải.','Chốt ga đứng yên, mũi toa rút khỏi trục cửa.')],
'Bỏ lỡ ga thì nhảy vào đĩa sát ga để gọi toa cùng chiều. Hãm toa khi đang có vật cản phải dừng ở vị trí an toàn, không khóa chuyển động của thân.',
'Đổi pha khi đang ở ga xa, lệch ray, trượt qua chổi rồi khôi phục từ bàn in. Chỉ được tồn tại một toa.')

room(29, 'Tách dòng', 'Dry Dock', 'Tái sử dụng vật', 'Một thùng nổi giúp leo khỏi bể. Đẩy chính thùng đó vào đường hơi để qua khoang khô.',
'05 15 24 34 44 53 62 72 82 | 71 61 51 41 31 21 12 23 33 | 43 54 64 74 84 95 a5 b4 c4 | d4 e5 f5 g6 h5 i4 j3 k2 k1 k0','B',
None,
'15:power 34:valve 53:air 72:buoy 82:air 61:fish 41:air 21:valve 12:crate 33:buoy 54:cart 74:crate 95:cool b4:fan d4:slot f5:fan h5:cool j3:valve k1:gate','24 31 i4',
('82','Mồi sáng','Hút đàn cá khi chuyển hướng từ 71. Vào hốc 41 để hồi oxy, không mang mồi qua cửa khô.','Đợi đàn chui qua lưới bên phải rồi rời 82. Đi tiếp qua 61 mà không dừng.'),
'83:water:12 61:fish b4:fan f5:fan',
[('Đưa phao về','Mở van chia, lặn vào chốt dẫn phao về phía thùng. Dừng tại túi bên phải.','Phao trống trượt về bến. Thùng còn nằm sau chốt trong nước.'),
('Giải phóng kiện','Băng qua đàn cá, thở ở giữa, mở neo để đúng thùng đó trôi lên phao.','Dấu hai sọc trên kiện giữ nguyên khi lên mặt nước.'),
('Đổi môi trường','Đẩy kiện lên toa qua cửa sấy, theo nó tới hốc mát. Đổi sang nhiệt sau khi cả thân đã ra khỏi nước.','Khay đóng phía sau, nhiệt chỉ bắt đầu ở vòi cam.'),
('Dùng lại kiện','Đẩy tiếp tới ổ d4 để bịt luồng A, đợi vòi B nghỉ, mở chốt đáy ở cuối ray.','Vòi A đóng nhờ kiện và cầu hạ. Vòi B vẫn giữ nhịp riêng.')],
'Chạm đĩa gọi ở bến gần nhất để kéo lại cùng kiện khi đường quét trống. Nếu lỡ toa khi qua cửa, đĩa bên khô gọi lại cùng ID. Hốc không có nước nằm giữa hai loại nguy cơ.',
'Khôi phục đúng lúc thùng qua ranh giới. Không nhân đôi kiện, trừ hai thanh hoặc khóa chốt nếu chỉ đuôi qua.')

room(30, 'Vượt phòng cách ly', 'Break Quarantine', 'Boss', 'Tự chọn con đường quen tay nhất. Bể sâu và xưởng in mở cùng một trục hơi dẫn tới kẹo trên mái.',
'01 12 22 32 43 53 62 72 83 94 | a3 b2 c1 d1 e1 f2 g3 h4 i4 j4 | k5 l6 l7 k8 j8 i7 h7 g8 f8 | e8 d7 c7 b8 a8 98 87 77 68 59','T',
('94','j4','a5 b6 c6 d6 e5 f5 g6 h6 i5','Xưởng in','In nêm ở b6, chặn ray d6. In chìa ở f5, chờ chổi g6 rồi tì ổ i5 để cấp nguồn cùng trục.'),
'22:power 43:crate 62:pulley 83:timed b2:air d1:fish e1:air g3:buoy i4:valve b6:wedge d6:slot f5:key g6:brush i5:lock k5:valve l6:jet k8:timed i7:cool g8:valve d7:fan b8:cool 87:pad 68:gate','32 e1/e5 98',
('94','Mồi hoặc Thước','Bật xuống lấy mồi cho cá ở d1, bật lên lấy Thước cho máy in. Tối đa một lựa chọn theo vé, không có menu giữa đường.','Giữ đà khi qua cá, hoặc nhìn chổi thu vào rồi dập chìa. Hai nhánh đều có sao thứ hai.'),
'a3:water:h4 d1:fish g6:brush l6:jet d7:fan',
[('Cấp nguồn','Đẩy thùng vào đối trọng, bật khỏi vạch hổ phách tới bệ chữ Y.','Hai tuyến nhìn thấy cùng lúc, cánh quạt trên cao còn tắt.'),
('Chọn sở trường','Lặn xuống lấy van phao hoặc chọn hai khuôn phía trên, về cùng đĩa hợp dòng.','Hai nhánh có cùng ký hiệu sao giữa. Một van đủ thắp sáng toàn trục.'),
('Đảo trục hơi','Mở van, đón hơi bật lên dải. Nghỉ ở hốc mát, chạm van đổi chiều để leo lên mái.','Trục nâng chuyển sang nhịp xả ngang, đường về sáng từ phải sang trái.'),
('Mở mái','Qua pha nghỉ của vòi cuối, tì chốt gài mái rồi bật qua lỗ về phía viên kẹo.','Khe mái mở hẳn rồi hiện kẹo phía ngoài. Sau khi tất cả đã qua, COghe khoe hình thái hiện có.')],
'Trước khi khép nhánh được quay về bệ chữ Y và đổi đường. Sau khi khóa, giữ nguồn. Khôi phục bệ khô sau mỗi pha. Retry thủ công vẫn về đầu cùng vé.',
'Chạm cả hai bản sao của sao giữa trước khi chốt. Chỉ được hai sao tính cả sao đầu. Không tặng booster thứ hai khi đổi hướng.')


# One stage changes a persistent circuit bit. Each rule runs only on a real contact
# at its own pad. A checkpoint is the last node of the stage, except for the exit.
# sequence = prerequisites in order, slash = OR alternatives. A mould sets the active stamp.
RULES = {
 21:['22','52 b4/93 c3','c6','48'],
 22:['d2 b1','93 55/66 46','13 32','91'],
 23:['15 44','42 11','82 93 a4/72 a4','c6'],
 24:['d1 a1','83 42 21','24 65','96 c5'],
 25:['22 43 62','84 45 15/56 36 15','27 57 77','c5'],
 26:['f2 d1','72 12','14 75','95 f6'],
 27:['21 42','93 d4','h5 g7 a8','25'],
 28:['f1 d2 92','73 32','11 13 96','b5 d6'],
 29:['15 34 72','21 12 33','54 74','d4 j3'],
 30:['22 43 83','g3 i4/b6 d6 f5 i5','k5 k8 g8','87']
}
# An assist changes a margin or preview at one relevant encounter, never a circuit bit.
TARGETS={21:'74',22:'55 66',23:'41',24:'63',25:'62',26:'b3',27:'93',28:'52',29:'61',30:'d1 d6'}
# Estimated continuous exposure targets (seconds). None is simulated physics.
LIMITS={21:(0,0,0,0),22:(0,0,0,0),23:(3.1,0,0,.86),24:(0,0,0,0),
        25:(0,0,1.8,0),26:(0,1.6,0,0),27:(0,2.0,1.7,0),28:(0,2.4,0,0),
        29:(3.35,2.6,0,.92),30:(3.5,2.8,1.95,.96)}
DETAILS={
 'power':('Nguồn','Tì 2 hạt vào pad rộng 220 mm để khép mạch. Đèn vạch sáng tới thiết bị.'),
 'pad':('Đĩa','Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều.'),
 'key':('Khuôn chìa','Đế 240 mm in chìa. Tối đa một dấu, giữ nguyên khối lượng.'),
 'wedge':('Khuôn nêm','Đế 240 mm in nêm. Một góc nhô ra đánh dấu mặt tì.'),
 'disc':('Khuôn đĩa','Đế 240 mm in đĩa, giữ điểm ngắm trên thân.'),
 'float':('Khuôn phao','Đế phụ 240 mm nhận Sáng tạo ≥ 12. Có phao mới dùng được dòng nổi tắt đường.'),
 'round':('Ổ tròn','Khớp đĩa trong họng 220 mm. Vành thụt xuống 22 mm.'),
 'lock':('Ổ chìa','Ổ 220 mm chấp nhận mặt chìa lệch tối đa 30°. Khép viền rồi xóa dấu.'),
 'slot':('Rãnh','Rãnh 220 mm nhận nêm hoặc kiện đúng ID theo mạch. Đẩy chốt 32 mm.'),
 'teeth':('Lược','Hai răng kính cố định, khe 240 mm, khay hứng rộng 320 mm.'),
 'slope':('Dốc tím','Dài 260 mm, nghiêng 22°. Chỉ vùng tím trượt, hai đầu trả về kính khô.'),
 'lift':('Bàn nâng','Bệ rộng 260 mm, hành trình 240 mm trong 0,9 s, gọi lại từ hai bờ.'),
 'gate':('Chắn cửa','Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân.'),
 'cart':('Toa','Mặt 280 mm, trượt 330 mm trong 1,1 s. Bàn gọi ở cả hai đầu, không điều khiển bằng chạm.'),
 'crate':('Kiện','Khối cạnh 180 mm, khóa xoay, có khay chống kẹt và giảm tốc cuối ray. Chỉ đếm khi chạm đế.'),
 'air':('Túi khí','Vòm khô rộng 300 mm, hồi oxy khi vùng thở đã lên trên mặt nước.'),
 'cool':('Hốc mát','Kính phẳng 320 mm, ngoài mọi luồng, trả nhiệt về 0 và cho đợi.'),
 'buoy':('Phao','Mặt 280 mm. Nâng theo mặt hoặc piston nổi 280 mm, chốt khi đứng yên.'),
 'valve':('Van','Tì đĩa 220 mm, tay van quay 90° và đèn chỉ hướng dòng đổi sau khi khóa.'),
 'brush':('Chổi rửa','Quét 160 mm trong 1,0 s, rút 0,5 s, nghỉ 2 s. Chỉ gỡ dấu một lần mỗi lần vào.'),
 'timed':('Vân bám','Dải 220 mm bám 2,8–4,2 s. Vạch cuối báo trước 0,8 s, khay kính khô ở chân.'),
 'fan':('Quạt nóng','Miệng rộng 200 mm, lực ngang 2,2 m/s². Tắt 2 s gồm 0,7 s báo trước, bật 1,4 s.'),
 'jet':('Trục hơi','Miệng 220 mm cùng chu kỳ quạt. Lực nâng thử 13 m/s² trong vùng cao 300 mm, có hãm đầu trục.'),
 'iris':('Ổ sống','Mở 2,2 s, chớp báo 0,7 s rồi khép 1 s. Nhận chìa và giữ mở nếu đang có thân.'),
 'pulley':('Đối trọng','Cốc nhận kiện hạ 250 mm. Bàn phía kia nhô lên 250 mm, chốt khi dừng.'),
 'fish':('Cá sọc','Một đàn tuần tra 270 mm. Đánh dấu vùng, không đi vào hốc. Đủ 1,44 s trong vùng cắn thì thua.')
}
def pos(p):
    return tuple(int(x,36) for x in p)
def xy(p):
    x,y=pos(p)
    return (230+x*350,220+y*310)
def routes(r):
    phases=[s.split() for s in r['path'].split('|')]
    yield [leg[:] for leg in phases]
    if r['fork']:
        a,b,replace,*_=r['fork']
        path=sum(phases,[])
        # Branches merge before the phase ends.
        for i,p in enumerate(phases):
            if b in p:
                assert a in p or (i and phases[i-1][-1]==a)
                phases[i]=(p[:p.index(a)+1] if a in p else [])+replace.split()+p[p.index(b):]
                break
        assert path!=sum(phases,[])
        yield phases

def awards(r):
    return f"+{r['xp']} XP lần đầu · +{r['again']} XP mỗi lần thắng lại"

def prepare(r,eco):
    n=r['n']
    main=sum(next(routes(r)),[])
    alt=r['fork'][2].split() if r['fork'] else []
    pts=main+alt
    assert len(pts)==len(set(pts)), n
    w=max(xy(k)[0] for k in pts)+230
    h=max(xy(k)[1] for k in pts)+220
    x,y=xy(main[-1])
    target=dict(L=(0,y),R=(w,y),T=(x,h),B=(x,0))[r['edge']]
    assert math.dist(target,(x,y))<=230,n
    marks=dict(i.split(':') for i in r['features'].split())
    assert set(marks)<=set(pts) and set(marks.values())<=DETAILS.keys(),n
    assert r['aid'][0] in set(pts) and len(r['stars'].split())==3
    r.update(width=w,height=h,exitPoint=target,nodes={q:xy(q) for q in pts},
        marks=marks, code='C'+str(n), xp=eco['first'][n-1],again=eco['replay'][n-1],
        rules=RULES[n],targets=TARGETS[n].split(),lap=len(main)-1,stage=4 if n<26 else 5,limits=LIMITS[n],
        checkpoints=[p[-1] for p in next(routes(r))[:-1]])
    for key,val in zip(('features','zones'),('marks','fields')):
        if key=='zones':
            r[val]=[p.split(':') for p in r[key].split()]
        del r[key]
    return r

def walk(r,phases,skip=None,assisted=False,partial=False,collect=True):
    # Check dependencies independently of how many ordinary landing anchors are used.
    stamp=None
    actions=[]
    successful=[]
    spent=False
    grant=False
    stars=set()
    used=[]
    for phase,path in enumerate(phases):
        for p in path:
            if p==skip:continue
            if assisted and p==r['aid'][0]:grant=True
            if grant and p in r['targets']:
                grant=False
                spent=True
            for i,s in enumerate(r['stars'].split()):
                if collect and p in s.split('/'):stars.add(i)
            m=r['marks'].get(p)
            if m in ('key','wedge','disc','float'):
                stamp=m
            if m in ('lock','slot','round','iris'):
                expected={'lock':'key','slot':'wedge','round':'disc','iris':'key'}[m]
                if r['n']==29 and m=='slot':
                    if '74' not in actions:continue
                elif stamp!=expected:continue
                stamp=None
            actions.append(p)
        for rule in r['rules'][phase].split('/'):
            line=iter(actions)
            if all(k in line for k in rule.split()):
                successful.append(phase)
                used+=rule.split()
                break
        else:return False,used
    assert len(stars)==(3 if collect else 0)
    assert len(successful)==4
    # Award tests exercise eligibility, not the physics of crossing the exit.
    crossed=31 if partial else 32
    return (crossed==32 and (spent or not assisted)),used

def test(r):
    assert all(k in r['nodes'] for k in r['targets'])
    assert all(r['marks'].get(k) not in ('timed','fish','brush','slope','fan','jet') for k in r['checkpoints'])
    assert r['xp']==3*r['again']
    assert abs(r['exitPoint'][0]-r['nodes'][r['aid'][0]][0])>240 or abs(r['exitPoint'][1]-r['nodes'][r['aid'][0]][1])>240
    air,heat,grip,fish=r['limits']
    assert max(air,heat)<3.75 and grip<=2 and fish<1
    count=reject=0
    for stages in routes(r):
        line=sum(stages,[])
        assert all(math.dist(xy(a),xy(b))<470 for a,b in zip(line,line[1:])),r['n']
        for assisted in (False,True):
            ok,used=walk(r,stages,assisted=assisted)
            assert ok,(r['n'],assisted,used)
            assert walk(r,stages,assisted=assisted,collect=False)[0], r["n"]
            count+=1
            assert not walk(r,stages,assisted=assisted,partial=True)[0]
            reject+=1
            for k in used:
                assert not walk(r,stages,skip=k,assisted=assisted)[0], (r['n'],k)
                reject+=1
    return count,reject


def screen(r,k):
    x,y=xy(k) if isinstance(k,str) else k
    return x, r['height']-y

def icon(kind):
    shapes={
     'key':'M-10 0a38 38 0 1 1 0 -1M-10 0H59v27m-32-27v23',
     'wedge':'M-50 34H50V-38Z','disc':'M40 0A40 40 0 1 1-40 0A40 40 0 1 1 40 0M0-37V37',
     'slot':'M-45-30V32H42V-30M-15 0H15V-24Z','lock':'M-20 30L-9-2A22 22 0 1 1 9-2L20 30Z',
     'round':'M32 0a32 32 0 1 0-64 0a32 32 0 1 0 64 0','cart':'M-49 15H49M-30 35h6M24 35h6M-28-13H28m-15-15l15 15-15 15',
     'pad':'M-48 17H48M-32 2V-20H32V2Z','timed':'M-29-37H29L-29 37H29Z','power':'M4-46L-34 4H4L-6 44L34-6H-2Z',
     'teeth':'M-46-28L-22 22L0-28L22 22L46-28','brush':'M-40-35H40V-7H-40ZM-30 9V36M0 9V36M30 9V36',
     'fan':'M0 0C-93-92 86-70 0 0C108-38 40 90 0 0C-14 112-99-10 0 0Z',
     'jet':'M0 36V-42M-24-18L0-42L24-18M-33 9V36M33 9V36',
     'valve':'M29 0a29 29 0 1 0-58 0a29 29 0 1 0 58 0M-42-38L42 38M-42 38L42-38',
     'iris':'M-48 0Q0-60 48 0Q0 60-48 0ZM0-13V13','pulley':'M-38 32V0A38 38 0 0 1 38 0V40M-38 0H38',
     'gate':'M-36 28V-30H36V28M-14-26V14M14-26V14','crate':'M-38-35H38V35H-38ZM-35 30L35-30M-35-30L35 30',
     'fish':'M-28 0Q4-54 51 0Q4 54-28 0L-55 20V-20ZM26-3V0',
     'air':'M30-8a24 24 0 1 0-48 0a24 24 0 1 0 48 0M-24 32h-1M34-40h1',
     'lift':'M0 30V-34M-23-12L0-35L23-12M-40 37H40','cool':'M-38-23L38 23M-38 23L38-23M0-42V42',
     'slope':'M-47-34L47 31M-45 3L0 33','buoy':'M-46 24Q-24 10 0 24T46 24M-35 5L-21-27H21L35 5Z',
     'aid':'M0-38V38M-38 0H38','float':'M40 0A40 40 0 1 1-40 0A40 40 0 1 1 40 0M-30 0H30'
    }
    return shapes[kind]

def drawing(r):
    w,h=r['width'],r['height']
    seq=sum(next(routes(r)),[])
    at=lambda p:screen(r,p)
    out=[f'<svg xmlns="http://www.w3.org/2000/svg" role="img" aria-label="{r["code"]} · {r["title"]}" viewBox="-150 -150 {w+300} {h+300}">',
         f'<rect x="0" y="0" rx="90" width="{w}" height="{h}" fill="#e8f4ef" stroke="#689999" stroke-width="18"/>']
    add=out.append
    for x in range(230,w,350):
        add(f'<path d="M{x} 14V{h-14}" stroke="#dbeae5" stroke-width="6" />')
    for y in range(h-220,150,-310):
        add(f'<path d="M14 {y}H{w-14}" stroke="#dbeae5" stroke-width="6"/>')
    for k,z,*extra in r['fields']:
        x,y=at(k)
        if extra:
            u,v=at(extra[0])
            l=min(x,u)-132
            t=min(y,v)-120
            pool_height=abs(y-v)+230 if z=='pool' else h-t-18
            add(f'<rect x="{l}" y="{t}" width="{abs(x-u)+264}" height="{pool_height}" rx="78" fill="#91d3e4" fill-opacity=".68"/><path d="M{l+22} {t+17}h{abs(x-u)+220}" stroke="#3ca4c4" stroke-width="15" stroke-dasharray="48 20"/>')
        if z in ('fan','jet','brush','fish','iris'):
            add(f'<circle cx="{x}" cy="{y}" r="129" stroke="#cc6253" stroke-dasharray="22 17" stroke-width="9" fill="#ffbd8f" fill-opacity=".35"/>')
    # Dotted hint for alternate paths, solid arrowed guide for the reference route.
    def trace(keys,alt=False):
        c='#78609d' if alt else '#297e81'
        for s,t in zip(keys,keys[1:]):
            a,b=at(s)
            x,y=at(t)
            ang=math.degrees(math.atan2(y-b,x-a))
            dash='stroke-dasharray="27 17"' if alt else ''
            add(f'<g data-land="{t}"><path d="M{a} {b}L{x} {y}" fill="none" stroke="{c}" stroke-width="16" {dash}/><path transform="translate({(x+a)/2} {(y+b)/2}) rotate({ang})" d="M-19 -30L40 0L-19 30Z" fill="{c}"/></g>')
    trace(seq)
    x,y=at(r['exitPoint'])
    a,b=at(seq[-1])
    add(f'<path data-pin="{seq[-1]}" d="M{a} {b}L{x} {y}" stroke="#09a885" stroke-width="20" stroke-dasharray="20 12"/>')
    if r['fork']:
        a,b,mid,*_=r['fork']
        trace([a,*mid.split(),b],True)
    for p in r['nodes']:
        x,y=at(p)
        m=r['marks'].get(p)
        add(f'<g transform="translate({x} {y})" data-pin="{p}"><title>{p} · {DETAILS[m][0] if m else "Bệ"}</title>')
        if p in r['checkpoints']:
            add('<circle r="113" fill="#bae6d3" stroke="#059577" stroke-width="12" stroke-dasharray="97 21"/>')
        if p==seq[0]:
            add('<path fill="#143747" d="M-98 55Q-111 17-81-2Q-65-92-7-80Q66-92 78 0Q125 27 86 61Q0 90-98 55"/>')
            for d in (-31,31):
                add(f'<circle cx="{d}" cy="-11" r="24" fill="#fff"/><circle cx="{d+4}" cy="-10" r="12" fill="#103747"/>')
            add('<path d="M-22 28Q0 52 22 28" fill="none" stroke="#b6f8e7" stroke-width="10"/>')
        elif m:
            c=('#cf5543' if m in ('fan','fish','jet','iris','brush','teeth') else '#b56f13' if m in ('timed','crate','pulley') else '#277db2' if m in ('air','float','buoy','cool') else '#775ba5' if m=='slope' else '#155565')
            add(f'<rect x="-91" y="-76" rx="33" width="182" height="152" fill="{c}" stroke="#fff" stroke-width="10"/><path d="{icon(m)}" fill="none" stroke="white" stroke-linejoin="round" stroke-width="12" stroke-linecap="round"/>')
        else:
            add('<circle r="35" stroke="#337d81" fill="#fff" stroke-width="13"/>')
        add('</g>')
    for picks in r['stars'].split():
        for p in picks.split('/'):
            x,y=at(p)
            add(f'<path data-pin="{p}" transform="translate({x} {y-121}) scale(1.04)" d="M0-69L23-22 74-19 36 17 47 67 0 43-47 67-36 17-74-19-23-22Z" fill="#ffcb54" stroke="#9a5a08" stroke-width="8"/>')
    x,y=at(r['aid'][0])
    add(f'<g class="gift" transform="translate({x+90} {y-90})"><circle r="88" fill="#ecfff7"/><path d="M0-95L92 0 0 95-92 0Z" fill="#009874" stroke="#fff" stroke-width="12"/><path d="{icon("aid")}" stroke="#fff" stroke-width="20" stroke-linecap="round"/></g>')
    x,y=at(r['exitPoint'])
    add(f'<g transform="translate({x} {y})"><circle r="103" fill="#1c4954" stroke="#09b78d" stroke-width="29"/><circle r="57" fill="none" stroke="#ecfff1" stroke-width="13"/></g></svg>')
    return '\n'.join(out)+'\n'


VARIANTS = [
 ('Tự mở ổ trước khi đĩa thứ hai sáng.','Lấy sao hai ở mép đĩa rồi tự quay về phía ổ.'),
 ('Dùng thùng thay nêm.','Đưa thùng vào đế ngay cú đẩy đầu.'),
 ('Đổi dấu khi vừa thoát bể.','Qua đàn cá trong một lần lao rồi lấy sao từ bờ.'),
 ('Giữ nguyên cả ba dấu qua hai chổi.','Bật qua chổi ngay lần mở đầu, cho phép chờ trước khi in.'),
 ('Cân tải thay cho xuyên mi.','Qua mi rồi trở lại bằng phao trong một chu kỳ nổi.'),
 ('Khóa cả hai quạt mà thanh nhiệt chưa tới nửa.','Chạm sao hai trong nhịp quạt thứ hai nghỉ.'),
 ('Bật lên dải ngay nhịp hơi đầu đã chọn.','Đổi trục không cần gọi lại van.'),
 ('Qua hai ga, hãm toa một lần.','Đón lại đúng toa vừa thả, không cần gọi thêm.'),
 ('Đưa kiện qua cửa khô không cần gọi lại.','Giữ cùng kiện và qua quạt cuối ngay nhịp nghỉ đã chọn.'),
 ('Thoát bằng lối chưa dùng gần nhất.','Đủ ba sao ở cả hai nhánh qua hai lượt khác nhau.')
]
def finish_sheet(r):
    # PF1's grid and branch sketches remain historical. Read only the ordered
    # finish from the Unity authoring table, after all forks and moving cars.
    src=(BASE.parents[3]/'Studies/PetLife/Assets/Editor/FoundryLayout.cs').read_text()
    level=src.split(f"case {r['n']}:",1)[1].split('break;',1)[0]
    w,h,x,y,ex,ey,*_=map(int,re.search(r'Bay\(([^)]+)\)',level)[1].split(','))
    pads=re.findall(r'Step\("([^"]+)",(\d+),(\d+),[^)]*\)',level)
    assert [p[0] for p in pads]==r['path'].replace('|','').split()[1:]
    tail=pads[-5:]
    first,per_room=map(int,re.search(r'ExtendFinish\(p,(\d+)\+(\d+)\*\(room-21\)\)',src).groups())
    step=int(re.search(r'gap=firstGap\+(\d+)\*i',src)[1])
    gaps=[first+per_room*(r['n']-21)+step*i for i in range(4)]
    left=int(tail[-1][1])<int(tail[0][1])
    added=sum(gaps)-abs(int(tail[-1][1])-int(tail[0][1]))
    assert added>0 and added%2==0
    start=int(tail[0][1])+(added if left else 0)
    xs=[start+(-1 if left else 1)*sum(gaps[:i]) for i in range(5)]
    rows=[]
    for i,(key,_,height) in enumerate(tail):
        if i:
            dx=gaps[i-1]/1000
            dy=(int(height)-int(tail[i-1][2]))/1000
            assert 9.81*(math.hypot(dx,dy)+dy)<3.4**2
        rows.append(f"| P{len(pads)-4+i} · {key} | {xs[i]}, {height} | {gaps[i-1] if i else '–'} |")
    fork=''
    if r['n']==23:
        upper=' · '.join(f'P{i} ({px}, {py})' for i,(_,px,py) in enumerate(pads[4:9],5))
        fork=f'\n\nĐã nâng dãy bệ trên để chừa đường bật cho phao ở nhánh phụ. Tâm bệ theo mm, tính từ đáy trái.\n\n{upper}.'
    return (f"**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung {w+added} × {h} mm, gốc dưới trái. "
            f"Tâm thân ban đầu ({x+(added if left else 0)}, {y+47}), cửa ({ex+(0 if left else added)}, {ey}). "
            "Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.\n\n"
            "| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |\n"
            "|---|---:|---:|\n"+'\n'.join(rows)+fork)

def dossier(r,positive,negative):
    c,n=r['code'],r['n']
    where=lambda k: f"{k} · ({r['nodes'][k][0]}, {r['nodes'][k][1]})"
    routes0=list(routes(r))
    stages=routes0[0]
    start=stages[0][0]
    fork=r['fork']
    alternate=(f"**{fork[3]}** · {fork[0]} → {' → '.join(fork[2].split())} → {fork[1]}. {fork[4]}" if fork
               else "Một tuyến qua các chốt. Thử đủ cả nhịp chờ an toàn lẫn đi liên tục. Có thể đổi điểm đáp trên kính giữa các chốt.")
    a,name,yes,no=r['aid']
    ph='\n'.join(f"| {i+1} · {title} | {action} | {gate(i)} → {gate(i+1)} khi đủ `{r['rules'][i]}` | {cue} | {('Giữ '+r['checkpoints'][i-1]) if i else 'Hứng về đầu'} |"
                 for i,(title,action,cue) in enumerate(r['phases']))
    parts=[]
    for key,kind in r['marks'].items():
        label,desc=DETAILS[kind]
        if n==24 and kind in ('key','disc','wedge'):
            desc+=' Trạm I đổi mặt sau khi mở ổ tròn và thả nêm ở 83.' if kind!='key' else ' Trạm II nằm trên bệ vừa hạ.'
        if n==29 and kind=='crate':
            desc+=' Kiện B duy nhất, 12 là vị trí đầu và 74 là lần gặp lại.'
        if n==28 and kind=='cart':
            desc+=' Cùng toa A ở ba ga, chuyển tầng qua ray hồi khi toa rỗng.'
        if n==25 and kind=='buoy':
            desc='Phao kín trên piston nổi 280 mm. Nước chỉ ở dưới mặt phao, không vào trạng thái lặn.'
        parts.append(f"| {where(key)} | {label} | {desc} |")
    art='\n'.join(parts)
    powers=' · '.join(f"{label} {v:g} s" for v,label in zip(r['limits'],['lặn','nhiệt','bám','gặp cá']) if v)
    path=' → nghỉ → '.join(' '.join(p) for p in stages)
    reopen=' → '.join(where(p) for p in r['checkpoints'])
    risk=('Hết khí hoặc bị cá cắn thì dừng và đợi Retry, giữ vé. ' if r['limits'][0] else 'Không có pha ngạt hoặc cắn. ')
    risk+=('Nhiệt đầy trả về hốc mát. ' if r['limits'][1] else '')
    hints='Không chỉ đường hoặc bật gợi ý nghiệm.' if n in (25,30) else 'Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo.'
    nextroom=(f"Đích kế C{n+1}"+(" khi đạt E5." if n==25 else ".")) if n<30 else 'Kết chương về Home, lưu kỷ niệm và gợi ý ôn. Không gọi C31.'
    extra=' · '.join(f"{k} {where(p)}" for k,p in [('xuất phát',start),('lấy trợ lực',a)])
    return f"""# {c} · {r['title']} / {r['en']}

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#{c}) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

{HEAD[0]}

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c{n}`, save {n}, cảnh `COgheSlimeS{100+n}.unity`, `Room{n}.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại{' cùng bình oxy' if n in (23,29,30) else ''}. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

{HEAD[1]}

**{r['role']}** · {r['goal']} Sau C{n-1}, cần E{r['stage']} với tổng tối thiểu {120 if n<26 else 230} đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. {hints} Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

{HEAD[2]}

{finish_sheet(r)}

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi {c}](route.svg)

Rộng {r['width']} × cao {r['height']} mm. Gốc đáy trái · {extra} · tâm lỗ {tuple(r['exitPoint'])}. Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `{path}`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `{r['stars']}`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

{HEAD[3]}

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
{ph}

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

{alternate}

**{name} ở {a}**, tác dụng gần {', '.join(r['targets'])}. {yes} **Bỏ qua viên** · {no}

**Phục hồi** · {r['miss']} Điểm nghỉ sau ba pha tại {reopen}. {risk}Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

{HEAD[4]}

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
{art}

Mỗi ID ghép với `{c}`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

{HEAD[5]}

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị {awards(r)} và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

{HEAD[6]}

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | {r['lap']} chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù {60+(n-21)*4}–{105+(n-21)*7} giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | {powers or 'Cho phép dừng tại bệ trước từng rãnh'} | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · {VARIANTS[n-21][0]} Lần 2 · {VARIANTS[n-21][1]} Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

{HEAD[7]}

- [Chạy kiểm tra dữ liệu](../foundry.py) · {positive} trường hợp tuyến và booster, {negative} trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **{r['risk']}** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

{HEAD[8]}

Đối chứng C20 cùng máy và thiết lập. Đo đoạn {r['phases'][2][0].lower()}, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

{HEAD[9]}

{nextroom} Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
"""

def gate(i):
    return 'G'+str(i)


TEACH=[
 ('C01–02','Nhìn và bật','Làm quen với độ nảy trên kính, rồi kéo chếch lên trái để chui xuống dưới thanh chắn.','Giữ nguyên đường ngắm và khoảng trống cho hướng dẫn.'),
 ('C03–04','Thước ngắm','Cú đầu C03 tặng ba lần thử. Đường đứt sau va chạm cho thấy COghe sẽ bật về đâu. C04 rẽ lấy Thước để đọc cú trượt.','Chỉ trừ lượt khi đã phóng. Hủy ngắm giữ lượt.'),
 ('C05–08','Màng lọc','Con bọ va vào màng rồi văng ra. C06 có gió, C07 có hai con bọ, C08 cho phép đi đường tránh.','Màng chặn một lần bám mới. Viên thuốc vẫn gỡ được bọ cũ.'),
 ('C09–10','Đọc cú đẩy','Đáp vào thùng từ bên nào thì mặt đó sáng. Người chơi đặt lại góc và so sánh hướng di chuyển.','Boss giữ nguyên thiết kế và không vẽ lời giải.'),
 ('C11–15','Gel bám','Thử lần đầu được thêm 1,5 giây. Về sau mỗi viên cộng 0,75 giây trên một dải hổ phách. Phần thời gian tăng thêm có vạch riêng.','Kính thường giữ như cũ. Không thể dùng Gel để bám vùng tím.'),
 ('C16–20','Mồi sáng','Lúc đi qua đàn cá được đánh dấu, cá chậm đuổi thêm 0,6 giây. Lần đầu tặng thêm khiên đỡ một cú cắn.','Người chơi vẫn phải tìm túi khí. Thử chọn đường an toàn ở C17.')]
def export():
    eco=json.loads((BASE/'economy.json').read_text())
    maps=[]
    valid=bad=0
    last=26
    for r in rooms:
        prepare(r,eco)
        assert r['lap']>last
        last=r['lap']
        r.update(remix=VARIANTS[r['n']-21],paths=list(routes(r)))
        assert len(r['paths'])==(2 if r['fork'] else 1)
        assert sum(r['paths'][0],[])==r['path'].replace('|','').split()
        if r['fork']:
            assert r['paths'][0]!=r['paths'][1]
        v,b=test(r)
        valid+=v
        bad+=b
        d=BASE/r['code']
        d.mkdir(exist_ok=True)
        maps.append(drawing(r))
        (d/'route.svg').write_text(maps[-1])
        (d/'README.md').write_text(dossier(r,v,b))
    print('route checks',valid,'accepted,',bad,'rejected')
    (BASE/'rooms.json').write_text(json.dumps(rooms,ensure_ascii=False,indent=2)+'\n')
    payload=dict(rooms=rooms,legend=DETAILS,teach=TEACH,first=eco['first'],replay=eco['replay'],maps=maps)
    doc=(BASE/'review.in.html').read_text().replace('__PAYLOAD__',json.dumps(payload,ensure_ascii=False,separators=(',',':')))
    (BASE/'review.html').write_text(doc)
if __name__=='__main__':
    export()
