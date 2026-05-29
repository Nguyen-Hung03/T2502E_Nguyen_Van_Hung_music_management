using Microsoft.EntityFrameworkCore;
using Music_Management.Models;

namespace Music_Management.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context, bool isDevelopment)
    {
        if (!isDevelopment)
        {
            return;
        }

        context.Database.Migrate();

        // Reset development data only.
        context.Songs.RemoveRange(context.Songs);
        context.Singers.RemoveRange(context.Singers);
        context.Composers.RemoveRange(context.Composers);
        context.SaveChanges();

        var singers = new List<Singer>
        {
            new() { Name = "Sơn Tùng M-TP", Biography = "Ca sĩ nhạc trẻ Việt Nam với nhiều ca khúc nổi bật.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/singers/son_tung.jpg" },
            new() { Name = "Mỹ Tâm", Biography = "Ca sĩ pop ballad nổi tiếng và giàu cảm xúc.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/singers/my_tam.jpg" },
            new() { Name = "Noo Phước Thịnh", Biography = "Ca sĩ V-pop có giọng hát truyền cảm.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/singers/noo.jpg" },
            new() { Name = "Hồ Ngọc Hà", Biography = "Ca sĩ và người mẫu Việt Nam có phong cách hiện đại.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/singers/ho_ngoc_ha.jpg" },
            new() { Name = "Erik", Biography = "Ca sĩ trẻ với nhiều bản hit được yêu thích.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/singers/erik.jpg" }
        };

        var composers = new List<Composer>
        {
            new() { Name = "Khắc Hưng", Biography = "Nhạc sĩ và nhà sản xuất âm nhạc được nhiều ca sĩ lựa chọn.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/composers/khac_hung.jpg" },
            new() { Name = "OnlyC", Biography = "Nhạc sĩ, producer với nhiều bản hit hiện đại.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/composers/onlyc.jpg" },
            new() { Name = "Huy Tuấn", Biography = "Nhạc sĩ gạo cội của V-pop với nhiều sáng tác chất lượng.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/composers/huy_tuan.jpg" },
            new() { Name = "Dương Khắc Linh", Biography = "Nhạc sĩ và producer theo phong cách hiện đại.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/composers/duong_khac_linh.jpg" },
            new() { Name = "Nguyễn Hải Phong", Biography = "Nhạc sĩ với nhiều ca khúc nổi bật trong làng nhạc Việt.", ImageUrl = "https://res.cloudinary.com/demo/image/upload/v1/composers/nguyen_hai_phong.jpg" }
        };

        context.Singers.AddRange(singers);
        context.Composers.AddRange(composers);
        context.SaveChanges();

        var songSeeds = new List<(string Title, string Lyrics, string ThumbnailUrl, string Mp3Link, DateTime ReleaseDate)>
        {
            ("Sớm Mai Trở Lại", "<p>Bài hát về niềm tin và hành trình bắt đầu lại.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_01.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_01.mp3", new DateTime(2018, 1, 15)),
            ("Cơn Mưa Đầu Phố", "<p>Ca khúc nhẹ nhàng kể về con phố trong mùa mưa đầu mùa.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_02.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_02.mp3", new DateTime(2018, 3, 2)),
            ("Đêm Dài Thành Phố", "<p>Âm thanh đô thị và nỗi nhớ trong đêm muộn.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_03.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_03.mp3", new DateTime(2018, 5, 20)),
            ("Miền Ký Ức", "<p>Gợi nhớ những kỷ niệm đẹp của tuổi trẻ.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_04.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_04.mp3", new DateTime(2018, 7, 11)),
            ("Nhịp Tim Ban Mai", "<p>Bản nhạc tích cực cho ngày mới đầy năng lượng.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_05.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_05.mp3", new DateTime(2018, 9, 1)),
            ("Lặng Nghe Gió", "<p>Ballad về sự lắng nghe và thấu cảm.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_06.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_06.mp3", new DateTime(2018, 11, 23)),
            ("Qua Con Phố Cũ", "<p>Hình ảnh quen thuộc của nơi từng gắn bó.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_07.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_07.mp3", new DateTime(2019, 1, 10)),
            ("Bên Khung Cửa Sổ", "<p>Những suy tư về tình yêu và thanh xuân.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_08.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_08.mp3", new DateTime(2019, 2, 14)),
            ("Tiếng Đàn Đêm", "<p>Giai điệu acoustic ấm áp trong đêm lặng.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_09.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_09.mp3", new DateTime(2019, 4, 4)),
            ("Ngày Không Mưa", "<p>Ca khúc về sự thảnh thơi và biết ơn.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_10.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_10.mp3", new DateTime(2019, 6, 18)),
            ("Mùa Hè Chạy", "<p>Không khí sôi động của những chuyến đi xa.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_11.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_11.mp3", new DateTime(2019, 8, 9)),
            ("Một Lần Nữa", "<p>Lời tâm sự về cơ hội thứ hai trong tình cảm.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_12.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_12.mp3", new DateTime(2019, 10, 3)),
            ("Phố Lên Đèn", "<p>Cảnh phố đêm và những bước chân đơn độc.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_13.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_13.mp3", new DateTime(2019, 12, 22)),
            ("Giấc Mơ Nhỏ", "<p>Giữ lại giấc mơ trong veo của tuổi học trò.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_14.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_14.mp3", new DateTime(2020, 1, 29)),
            ("Tia Nắng Cuối", "<p>Hy vọng xuyên qua những ngày buồn bã.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_15.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_15.mp3", new DateTime(2020, 3, 17)),
            ("Nơi Xa Có Ai", "<p>Gửi lời hỏi thăm đến người ở phía xa.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_16.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_16.mp3", new DateTime(2020, 5, 5)),
            ("Con Đường Cũ", "<p>Tìm lại mình trên con đường quen năm nào.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_17.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_17.mp3", new DateTime(2020, 6, 26)),
            ("Bản Nhạc Mùa Thu", "<p>Gam màu mùa thu và nỗi nhớ khe khẽ.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_18.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_18.mp3", new DateTime(2020, 8, 14)),
            ("Lặng Yên", "<p>Khoảnh khắc yên tĩnh giữa đời sống vội vàng.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_19.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_19.mp3", new DateTime(2020, 10, 1)),
            ("Giữ Lấy Ánh Sao", "<p>Thông điệp về niềm tin và sự bền bỉ.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_20.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_20.mp3", new DateTime(2020, 11, 19)),
            ("Viết Lên Trời", "<p>Khúc hát về ước mơ lớn và hành động.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_21.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_21.mp3", new DateTime(2021, 1, 8)),
            ("Con Sóng Đêm", "<p>Nhịp sống thành phố trong bóng tối lung linh.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_22.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_22.mp3", new DateTime(2021, 2, 27)),
            ("Khi Nắng Tàn", "<p>Cảm xúc lúc chiều tà khi nắng vừa tắt.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_23.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_23.mp3", new DateTime(2021, 4, 12)),
            ("Nơi Gió Dừng", "<p>Khoảnh khắc tạm dừng để nghe lòng mình.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_24.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_24.mp3", new DateTime(2021, 6, 1)),
            ("Ngày Mai Sang", "<p>Bài hát truyền động lực vượt qua khó khăn.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_25.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_25.mp3", new DateTime(2021, 7, 23)),
            ("Khoảng Trời Riêng", "<p>Tôn vinh sự tự do và chất riêng cá nhân.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_26.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_26.mp3", new DateTime(2021, 9, 9)),
            ("Một Vòng Tay", "<p>Sự xoa dịu đến từ những điều giản dị.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_27.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_27.mp3", new DateTime(2021, 10, 30)),
            ("Thư Gửi Mùa Đông", "<p>Những dòng tâm sự gửi về mùa đông lạnh.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_28.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_28.mp3", new DateTime(2021, 12, 16)),
            ("Nhớ Em Trên Phố", "<p>Nỗi nhớ bất ngờ giữa dòng xe tấp nập.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_29.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_29.mp3", new DateTime(2022, 2, 2)),
            ("Bên Kia Đồi", "<p>Khung cảnh đồi cao và tình yêu bình yên.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_30.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_30.mp3", new DateTime(2022, 3, 25)),
            ("Mưa Hoa Rơi", "<p>Thông điệp trưởng thành sau những chia ly.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_31.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_31.mp3", new DateTime(2022, 5, 14)),
            ("Phía Sau Ánh Đèn", "<p>Giai điệu hiện đại kết hợp chất pop điện tử.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_32.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_32.mp3", new DateTime(2022, 7, 1)),
            ("Ngày Em Cười", "<p>Khúc ca vui tươi cho ngày hạnh phúc.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_33.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_33.mp3", new DateTime(2022, 8, 20)),
            ("Điểm Hẹn Cũ", "<p>Gặp lại bản thân trong những kỷ niệm xưa.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_34.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_34.mp3", new DateTime(2022, 10, 7)),
            ("Giữa Lòng Thành Phố", "<p>Tìm sự kết nối giữa đời sống tất bật.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_35.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_35.mp3", new DateTime(2022, 11, 25)),
            ("Như Chưa Từng Quen", "<p>Tình yêu cũ trở lại trong những giấc mơ.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_36.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_36.mp3", new DateTime(2023, 1, 13)),
            ("Mốc Thời Gian", "<p>Đánh dấu chặng đường mới của hành trình sống.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_37.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_37.mp3", new DateTime(2023, 3, 3)),
            ("Con Đường Mặt Trời", "<p>Chuyến đi tìm ánh sáng và sự lạc quan.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_38.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_38.mp3", new DateTime(2023, 4, 21)),
            ("Ngày Trong Xanh", "<p>Bản nhạc pop nhẹ cho mùa hè nắng đẹp.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_39.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_39.mp3", new DateTime(2023, 6, 9)),
            ("Đêm Có Trăng", "<p>Ballad lãng mạn dành cho đêm yên tĩnh.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_40.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_40.mp3", new DateTime(2023, 7, 28)),
            ("Gọi Tên Mùa Thu", "<p>Khúc hát thú vị với âm hưởng cổ điển.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_41.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_41.mp3", new DateTime(2023, 9, 15)),
            ("Sau Cửa Sổ", "<p>Kể chuyện qua khung cửa sổ nhỏ bên bàn làm việc.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_42.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_42.mp3", new DateTime(2023, 11, 2)),
            ("Tình Đầu Mùa", "<p>Cảm xúc rung động trong lần gặp đầu.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_43.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_43.mp3", new DateTime(2023, 12, 20)),
            ("Người Ở Lại", "<p>Thông điệp về sự chờ đợi và niềm chung thủy.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_44.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_44.mp3", new DateTime(2024, 2, 8)),
            ("Khoảnh Khắc Đẹp", "<p>Lưu giữ từng khoảnh khắc đẹp của tuổi trẻ.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_45.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_45.mp3", new DateTime(2024, 3, 29)),
            ("Ta Đi Cùng Nhau", "<p>Bài hát đồng đội và tình bạn gắn kết.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_46.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_46.mp3", new DateTime(2024, 5, 17)),
            ("Nhịp Sống Mới", "<p>Năng động, hiện đại, phù hợp playlist tập luyện.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_47.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_47.mp3", new DateTime(2024, 7, 6)),
            ("Nơi Trời Xa", "<p>Khúc ca mở rộng tầm nhìn và khát vọng.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_48.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_48.mp3", new DateTime(2024, 8, 24)),
            ("Ngày Về", "<p>Cảm giác trở về nhà sau những ngày xa cách.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_49.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_49.mp3", new DateTime(2024, 10, 12)),
            ("Hành Trình Mới", "<p>Bản kết đẹp mở ra một hành trình mới.</p>", "https://res.cloudinary.com/demo/image/upload/v1/songs/song_50.jpg", "https://res.cloudinary.com/demo/video/upload/v1/songs/song_50.mp3", new DateTime(2024, 11, 30))
        };

        var songs = new List<Song>();
        for (var i = 0; i < songSeeds.Count; i++)
        {
            var seed = songSeeds[i];
            var singer = singers[i % singers.Count];
            var composer = composers[i % composers.Count];

            songs.Add(new Song
            {
                Title = seed.Title,
                Lyrics = seed.Lyrics,
                ThumbnailUrl = seed.ThumbnailUrl,
                Mp3Link = seed.Mp3Link,
                ReleaseDate = seed.ReleaseDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                SingerId = singer.Id,
                ComposerId = composer.Id,
                Status = 1
            });
        }

        context.Songs.AddRange(songs);
        context.SaveChanges();
    }
}
