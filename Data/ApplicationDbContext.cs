using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DarElkotb.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
  : IdentityDbContext<IdentityUser<int>, IdentityRole<int>, int>(options)
{
  public DbSet<Book> Books { get; set; }
  public DbSet<Author> Authors { get; set; }
  public DbSet<Publisher> Publishers { get; set; }
  public DbSet<Category> Categories { get; set; }

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);

    builder.Entity<Book>().Property(b => b.Price).HasPrecision(18, 2);

    // Demo catalogue: classical Islamic books with covers drawn for this site.
    // Years are of writing (Gregorian) and often approximate.
    builder.Entity<Author>().HasData(
      new Author { Id = 1, Name = "الإمام النووي", Bio = "يحيى بن شرف النووي، إمام في الفقه والحديث من بلدة نوى بحوران. توفي سنة 676هـ.", ProfileImage = "annawawi.jpg" },
      new Author { Id = 2, Name = "الحافظ ابن كثير", Bio = "إسماعيل بن عمر بن كثير، مفسر ومحدث ومؤرخ عاش في دمشق. توفي سنة 774هـ.", ProfileImage = "ibn_kathir.jpg" },
      new Author { Id = 3, Name = "الإمام البخاري", Bio = "محمد بن إسماعيل، إمام المحدثين، وُلد في بخارى ورحل في طلب الحديث إلى أقطار كثيرة. توفي سنة 256هـ.", ProfileImage = "albukhari.jpg" },
      new Author { Id = 4, Name = "ابن هشام", Bio = "عبد الملك بن هشام، عالم بالأنساب واللغة وأخبار العرب، عاش في مصر. توفي في أوائل القرن الثالث الهجري.", ProfileImage = "ibn_hisham.jpg" },
      new Author { Id = 5, Name = "شيخ الإسلام ابن تيمية", Bio = "أحمد بن عبد الحليم، عالم مجتهد وُلد في حران وعاش في دمشق، وله مؤلفات كثيرة في العقيدة والفقه. توفي سنة 728هـ.", ProfileImage = "ibn_taymiyyah.jpg" },
      new Author { Id = 6, Name = "ابن قيم الجوزية", Bio = "محمد بن أبي بكر، تلميذ ابن تيمية، كتب في الفقه والسيرة وأعمال القلوب. توفي سنة 751هـ.", ProfileImage = "ibn_alqayyim.jpg" },
      new Author { Id = 7, Name = "ابن حجر العسقلاني", Bio = "أحمد بن علي بن حجر، حافظ عصره وصاحب «فتح الباري». توفي بالقاهرة سنة 852هـ.", ProfileImage = "ibn_hajar.jpg" },
      new Author { Id = 8, Name = "ابن قدامة المقدسي", Bio = "موفق الدين عبد الله بن أحمد، من كبار فقهاء الحنابلة. توفي بدمشق سنة 620هـ.", ProfileImage = "ibn_qudamah.jpg" },
      new Author { Id = 9, Name = "الإمام مالك بن أنس", Bio = "إمام دار الهجرة، وإليه يُنسب المذهب المالكي. توفي بالمدينة المنورة سنة 179هـ.", ProfileImage = "malik.jpg" },
      new Author { Id = 10, Name = "ابن الجوزي", Bio = "أبو الفرج عبد الرحمن بن علي، واعظ ومؤرخ وفقيه من بغداد، ومن أكثر العلماء تأليفًا. توفي سنة 597هـ.", ProfileImage = "ibn_aljawzi.jpg" },
      new Author { Id = 11, Name = "الإمام الشافعي", Bio = "محمد بن إدريس، إليه يُنسب المذهب الشافعي، ومن أوائل من صنف في أصول الفقه. توفي بمصر سنة 204هـ.", ProfileImage = "ashshafii.jpg" },
      new Author { Id = 12, Name = "ابن رجب الحنبلي", Bio = "عبد الرحمن بن أحمد، محدث وفقيه عاش في دمشق. توفي سنة 795هـ.", ProfileImage = "ibn_rajab.jpg" }
    );

    builder.Entity<Publisher>().HasData(
      new Publisher { Id = 1, Name = "سلسلة السنة والسيرة", Description = "إصدارات في الحديث الشريف والسيرة النبوية.", ContactEmail = "sunnah@example.com", Address = "القاهرة، مصر" },
      new Publisher { Id = 2, Name = "سلسلة الفقه والعقيدة", Description = "متون ومراجع في الفقه وأصوله والعقيدة.", ContactEmail = "fiqh@example.com", Address = "القاهرة، مصر" },
      new Publisher { Id = 3, Name = "سلسلة التفسير والتزكية", Description = "كتب في تفسير القرآن الكريم وأعمال القلوب.", ContactEmail = "tafsir@example.com", Address = "القاهرة، مصر" }
    );

    builder.Entity<Category>().HasData(
      new Category { Id = 1, Name = "حديث" },
      new Category { Id = 2, Name = "تفسير" },
      new Category { Id = 3, Name = "سيرة" },
      new Category { Id = 4, Name = "عقيدة" },
      new Category { Id = 5, Name = "فقه" },
      new Category { Id = 6, Name = "تزكية" }
    );

    builder.Entity<Book>().HasData(
      new Book
      {
        Id = 1,
        Title = "رياض الصالحين",
        Description = "من أكثر كتب الحديث انتشارًا في بيوت المسلمين. انتقى فيه الإمام النووي أحاديث في الأخلاق والآداب والعبادات، وصدّر كثيرًا من أبوابه بآيات من القرآن الكريم، فجاء رفيقًا يوميًا للقراءة والتربية.",
        Price = 180.00m,
        CoverImage = "riyad_alsalihin.jpg",
        AuthorId = 1,
        PublisherId = 1,
        CategoryId = 1,
        PublishDate = new DateTime(1271, 1, 1)
      },
      new Book
      {
        Id = 2,
        Title = "تفسير القرآن العظيم",
        Description = "من أشهر كتب التفسير بالمأثور. يفسر ابن كثير القرآن بالقرآن، ثم بالسنة، ثم بأقوال الصحابة والتابعين، بعبارة واضحة جعلته مرجعًا لطالب العلم والقارئ معًا.",
        Price = 650.00m,
        CoverImage = "tafsir_ibn_kathir.jpg",
        AuthorId = 2,
        PublisherId = 3,
        CategoryId = 2,
        PublishDate = new DateTime(1370, 1, 1)
      },
      new Book
      {
        Id = 3,
        Title = "صحيح البخاري",
        Description = "أصح الكتب بعد كتاب الله عند جمهور أهل العلم. انتقى الإمام البخاري أحاديثه بشروط دقيقة على مدى سنوات طويلة، ورتبها على أبواب الإيمان والعبادات والمعاملات والآداب.",
        Price = 520.00m,
        CoverImage = "sahih_albukhari.jpg",
        AuthorId = 3,
        PublisherId = 1,
        CategoryId = 1,
        PublishDate = new DateTime(846, 1, 1)
      },
      new Book
      {
        Id = 4,
        Title = "السيرة النبوية",
        Description = "من أقدم ما وصلنا في سيرة النبي ﷺ. هذّب فيه ابن هشام سيرة ابن إسحاق، فيصحب القارئ من مكة قبل البعثة إلى الهجرة وما بعدها في المدينة المنورة.",
        Price = 390.00m,
        CoverImage = "sirat_ibn_hisham.jpg",
        AuthorId = 4,
        PublisherId = 1,
        CategoryId = 3,
        PublishDate = new DateTime(828, 1, 1)
      },
      new Book
      {
        Id = 5,
        Title = "العقيدة الواسطية",
        Description = "رسالة مختصرة في عقيدة أهل السنة والجماعة، كتبها شيخ الإسلام ابن تيمية إجابة لطلب أحد قضاة واسط. من أكثر المتون التي تناولها العلماء بالشرح والتدريس.",
        Price = 75.00m,
        CoverImage = "aqidah_wasitiyyah.jpg",
        AuthorId = 5,
        PublisherId = 2,
        CategoryId = 4,
        PublishDate = new DateTime(1298, 1, 1)
      },
      new Book
      {
        Id = 6,
        Title = "مدارج السالكين",
        Description = "رحلة في منازل القلوب من اليقظة والتوبة إلى المحبة. يشرح فيه ابن القيم كتاب «منازل السائرين» للهروي، ويجمع بين عمق العلم ورقة الموعظة.",
        Price = 340.00m,
        CoverImage = "madarij_alsalikin.jpg",
        AuthorId = 6,
        PublisherId = 3,
        CategoryId = 6,
        PublishDate = new DateTime(1340, 1, 1)
      },
      new Book
      {
        Id = 7,
        Title = "بلوغ المرام",
        Description = "مختصر جمع أصول الأدلة الحديثية للأحكام الفقهية، مع ذكر من أخرج الحديث وبيان درجته في كثير من المواضع. متن أساسي لطلاب الفقه والحديث.",
        Price = 160.00m,
        CoverImage = "bulugh_almaram.jpg",
        AuthorId = 7,
        PublisherId = 1,
        CategoryId = 1,
        PublishDate = new DateTime(1425, 1, 1)
      },
      new Book
      {
        Id = 8,
        Title = "المغني",
        Description = "موسوعة في الفقه المقارن شرح بها ابن قدامة مختصر الخرقي. يعرض المسألة وأقوال الأئمة وأدلتهم ثم يرجح بينها، فصار من أهم مراجع الفقه الإسلامي.",
        Price = 890.00m,
        CoverImage = "almughni.jpg",
        AuthorId = 8,
        PublisherId = 2,
        CategoryId = 5,
        PublishDate = new DateTime(1210, 1, 1)
      },
      new Book
      {
        Id = 9,
        Title = "الموطأ",
        Description = "من أقدم كتب الحديث والفقه التي وصلتنا. جمع فيه الإمام مالك أحاديث النبي ﷺ وآثار الصحابة والتابعين وعمل أهل المدينة.",
        Price = 240.00m,
        CoverImage = "almuwatta.jpg",
        AuthorId = 9,
        PublisherId = 1,
        CategoryId = 1,
        PublishDate = new DateTime(770, 1, 1)
      },
      new Book
      {
        Id = 10,
        Title = "صيد الخاطر",
        Description = "خواطر قيّدها ابن الجوزي كلما سنحت له: في النفس والعلم واغتنام الوقت ومحاسبة الذات. فصول قصيرة تُقرأ في دقائق ويبقى أثرها طويلًا.",
        Price = 170.00m,
        CoverImage = "sayd_alkhatir.jpg",
        AuthorId = 10,
        PublisherId = 3,
        CategoryId = 6,
        PublishDate = new DateTime(1190, 1, 1)
      },
      new Book
      {
        Id = 11,
        Title = "الرسالة",
        Description = "من أوائل ما صُنف في علم أصول الفقه. يضع فيه الإمام الشافعي قواعد الاستدلال بالكتاب والسنة والإجماع والقياس، بلغة عربية بليغة.",
        Price = 210.00m,
        CoverImage = "arrisalah.jpg",
        AuthorId = 11,
        PublisherId = 2,
        CategoryId = 5,
        PublishDate = new DateTime(815, 1, 1)
      },
      new Book
      {
        Id = 12,
        Title = "لطائف المعارف",
        Description = "رفيق المسلم على مدار العام. يتتبع ابن رجب شهور السنة ومواسمها، ويذكر ما ورد في فضائلها من الأحاديث والآثار، وما يُستحب فيها من الأعمال.",
        Price = 220.00m,
        CoverImage = "lataif_almaarif.jpg",
        AuthorId = 12,
        PublisherId = 3,
        CategoryId = 6,
        PublishDate = new DateTime(1380, 1, 1)
      }
    );
  }
}
