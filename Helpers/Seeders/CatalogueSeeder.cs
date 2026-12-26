namespace DarElkotb.Helpers.Seeders;

public static class CatalogueSeeder
{
  // Demo catalogue: classical Islamic books with covers drawn for this site.
  // Years are of writing (Gregorian) and often approximate.
  public static async Task SeedAsync(ApplicationDbContext context)
  {
    // Only a brand new catalogue is filled, so books added or edited on the site are never touched
    if (await context.Books.AnyAsync() || await context.Authors.AnyAsync()
      || await context.Publishers.AnyAsync() || await context.Categories.AnyAsync())
      return;

    var nawawi = new Author { Name = "الإمام النووي", Bio = "يحيى بن شرف النووي، إمام في الفقه والحديث من بلدة نوى بحوران. توفي سنة 676هـ.", ProfileImage = "annawawi.jpg" };
    var ibnKathir = new Author { Name = "الحافظ ابن كثير", Bio = "إسماعيل بن عمر بن كثير، مفسر ومحدث ومؤرخ عاش في دمشق. توفي سنة 774هـ.", ProfileImage = "ibn_kathir.jpg" };
    var bukhari = new Author { Name = "الإمام البخاري", Bio = "محمد بن إسماعيل، إمام المحدثين، وُلد في بخارى ورحل في طلب الحديث إلى أقطار كثيرة. توفي سنة 256هـ.", ProfileImage = "albukhari.jpg" };
    var ibnHisham = new Author { Name = "ابن هشام", Bio = "عبد الملك بن هشام، عالم بالأنساب واللغة وأخبار العرب، عاش في مصر. توفي في أوائل القرن الثالث الهجري.", ProfileImage = "ibn_hisham.jpg" };
    var ibnTaymiyyah = new Author { Name = "شيخ الإسلام ابن تيمية", Bio = "أحمد بن عبد الحليم، عالم مجتهد وُلد في حران وعاش في دمشق، وله مؤلفات كثيرة في العقيدة والفقه. توفي سنة 728هـ.", ProfileImage = "ibn_taymiyyah.jpg" };
    var ibnAlQayyim = new Author { Name = "ابن قيم الجوزية", Bio = "محمد بن أبي بكر، تلميذ ابن تيمية، كتب في الفقه والسيرة وأعمال القلوب. توفي سنة 751هـ.", ProfileImage = "ibn_alqayyim.jpg" };
    var ibnHajar = new Author { Name = "ابن حجر العسقلاني", Bio = "أحمد بن علي بن حجر، حافظ عصره وصاحب «فتح الباري». توفي بالقاهرة سنة 852هـ.", ProfileImage = "ibn_hajar.jpg" };
    var ibnQudamah = new Author { Name = "ابن قدامة المقدسي", Bio = "موفق الدين عبد الله بن أحمد، من كبار فقهاء الحنابلة. توفي بدمشق سنة 620هـ.", ProfileImage = "ibn_qudamah.jpg" };
    var malik = new Author { Name = "الإمام مالك بن أنس", Bio = "إمام دار الهجرة، وإليه يُنسب المذهب المالكي. توفي بالمدينة المنورة سنة 179هـ.", ProfileImage = "malik.jpg" };
    var ibnAlJawzi = new Author { Name = "ابن الجوزي", Bio = "أبو الفرج عبد الرحمن بن علي، واعظ ومؤرخ وفقيه من بغداد، ومن أكثر العلماء تأليفًا. توفي سنة 597هـ.", ProfileImage = "ibn_aljawzi.jpg" };
    var shafii = new Author { Name = "الإمام الشافعي", Bio = "محمد بن إدريس، إليه يُنسب المذهب الشافعي، ومن أوائل من صنف في أصول الفقه. توفي بمصر سنة 204هـ.", ProfileImage = "ashshafii.jpg" };
    var ibnRajab = new Author { Name = "ابن رجب الحنبلي", Bio = "عبد الرحمن بن أحمد، محدث وفقيه عاش في دمشق. توفي سنة 795هـ.", ProfileImage = "ibn_rajab.jpg" };

    var sunnahSeries = new Publisher { Name = "سلسلة السنة والسيرة", Description = "إصدارات في الحديث الشريف والسيرة النبوية.", ContactEmail = "sunnah@example.com", Address = "القاهرة، مصر" };
    var fiqhSeries = new Publisher { Name = "سلسلة الفقه والعقيدة", Description = "متون ومراجع في الفقه وأصوله والعقيدة.", ContactEmail = "fiqh@example.com", Address = "القاهرة، مصر" };
    var tafsirSeries = new Publisher { Name = "سلسلة التفسير والتزكية", Description = "كتب في تفسير القرآن الكريم وأعمال القلوب.", ContactEmail = "tafsir@example.com", Address = "القاهرة، مصر" };

    var hadith = new Category { Name = "حديث" };
    var tafsir = new Category { Name = "تفسير" };
    var seerah = new Category { Name = "سيرة" };
    var aqidah = new Category { Name = "عقيدة" };
    var fiqh = new Category { Name = "فقه" };
    var tazkiyah = new Category { Name = "تزكية" };

    context.Books.AddRange(
      new Book
      {
        Title = "رياض الصالحين",
        Description = "من أكثر كتب الحديث انتشارًا في بيوت المسلمين. انتقى فيه الإمام النووي أحاديث في الأخلاق والآداب والعبادات، وصدّر كثيرًا من أبوابه بآيات من القرآن الكريم، فجاء رفيقًا يوميًا للقراءة والتربية.",
        Price = 180.00m,
        CoverImage = "riyad_alsalihin.jpg",
        Author = nawawi,
        Publisher = sunnahSeries,
        Category = hadith,
        PublishDate = new DateTime(1271, 1, 1)
      },
      new Book
      {
        Title = "تفسير القرآن العظيم",
        Description = "من أشهر كتب التفسير بالمأثور. يفسر ابن كثير القرآن بالقرآن، ثم بالسنة، ثم بأقوال الصحابة والتابعين، بعبارة واضحة جعلته مرجعًا لطالب العلم والقارئ معًا.",
        Price = 650.00m,
        CoverImage = "tafsir_ibn_kathir.jpg",
        Author = ibnKathir,
        Publisher = tafsirSeries,
        Category = tafsir,
        PublishDate = new DateTime(1370, 1, 1)
      },
      new Book
      {
        Title = "صحيح البخاري",
        Description = "أصح الكتب بعد كتاب الله عند جمهور أهل العلم. انتقى الإمام البخاري أحاديثه بشروط دقيقة على مدى سنوات طويلة، ورتبها على أبواب الإيمان والعبادات والمعاملات والآداب.",
        Price = 520.00m,
        CoverImage = "sahih_albukhari.jpg",
        Author = bukhari,
        Publisher = sunnahSeries,
        Category = hadith,
        PublishDate = new DateTime(846, 1, 1)
      },
      new Book
      {
        Title = "السيرة النبوية",
        Description = "من أقدم ما وصلنا في سيرة النبي ﷺ. هذّب فيه ابن هشام سيرة ابن إسحاق، فيصحب القارئ من مكة قبل البعثة إلى الهجرة وما بعدها في المدينة المنورة.",
        Price = 390.00m,
        CoverImage = "sirat_ibn_hisham.jpg",
        Author = ibnHisham,
        Publisher = sunnahSeries,
        Category = seerah,
        PublishDate = new DateTime(828, 1, 1)
      },
      new Book
      {
        Title = "العقيدة الواسطية",
        Description = "رسالة مختصرة في عقيدة أهل السنة والجماعة، كتبها شيخ الإسلام ابن تيمية إجابة لطلب أحد قضاة واسط. من أكثر المتون التي تناولها العلماء بالشرح والتدريس.",
        Price = 75.00m,
        CoverImage = "aqidah_wasitiyyah.jpg",
        Author = ibnTaymiyyah,
        Publisher = fiqhSeries,
        Category = aqidah,
        PublishDate = new DateTime(1298, 1, 1)
      },
      new Book
      {
        Title = "مدارج السالكين",
        Description = "رحلة في منازل القلوب من اليقظة والتوبة إلى المحبة. يشرح فيه ابن القيم كتاب «منازل السائرين» للهروي، ويجمع بين عمق العلم ورقة الموعظة.",
        Price = 340.00m,
        CoverImage = "madarij_alsalikin.jpg",
        Author = ibnAlQayyim,
        Publisher = tafsirSeries,
        Category = tazkiyah,
        PublishDate = new DateTime(1340, 1, 1)
      },
      new Book
      {
        Title = "بلوغ المرام",
        Description = "مختصر جمع أصول الأدلة الحديثية للأحكام الفقهية، مع ذكر من أخرج الحديث وبيان درجته في كثير من المواضع. متن أساسي لطلاب الفقه والحديث.",
        Price = 160.00m,
        CoverImage = "bulugh_almaram.jpg",
        Author = ibnHajar,
        Publisher = sunnahSeries,
        Category = hadith,
        PublishDate = new DateTime(1425, 1, 1)
      },
      new Book
      {
        Title = "المغني",
        Description = "موسوعة في الفقه المقارن شرح بها ابن قدامة مختصر الخرقي. يعرض المسألة وأقوال الأئمة وأدلتهم ثم يرجح بينها، فصار من أهم مراجع الفقه الإسلامي.",
        Price = 890.00m,
        CoverImage = "almughni.jpg",
        Author = ibnQudamah,
        Publisher = fiqhSeries,
        Category = fiqh,
        PublishDate = new DateTime(1210, 1, 1)
      },
      new Book
      {
        Title = "الموطأ",
        Description = "من أقدم كتب الحديث والفقه التي وصلتنا. جمع فيه الإمام مالك أحاديث النبي ﷺ وآثار الصحابة والتابعين وعمل أهل المدينة.",
        Price = 240.00m,
        CoverImage = "almuwatta.jpg",
        Author = malik,
        Publisher = sunnahSeries,
        Category = hadith,
        PublishDate = new DateTime(770, 1, 1)
      },
      new Book
      {
        Title = "صيد الخاطر",
        Description = "خواطر قيّدها ابن الجوزي كلما سنحت له: في النفس والعلم واغتنام الوقت ومحاسبة الذات. فصول قصيرة تُقرأ في دقائق ويبقى أثرها طويلًا.",
        Price = 170.00m,
        CoverImage = "sayd_alkhatir.jpg",
        Author = ibnAlJawzi,
        Publisher = tafsirSeries,
        Category = tazkiyah,
        PublishDate = new DateTime(1190, 1, 1)
      },
      new Book
      {
        Title = "الرسالة",
        Description = "من أوائل ما صُنف في علم أصول الفقه. يضع فيه الإمام الشافعي قواعد الاستدلال بالكتاب والسنة والإجماع والقياس، بلغة عربية بليغة.",
        Price = 210.00m,
        CoverImage = "arrisalah.jpg",
        Author = shafii,
        Publisher = fiqhSeries,
        Category = fiqh,
        PublishDate = new DateTime(815, 1, 1)
      },
      new Book
      {
        Title = "لطائف المعارف",
        Description = "رفيق المسلم على مدار العام. يتتبع ابن رجب شهور السنة ومواسمها، ويذكر ما ورد في فضائلها من الأحاديث والآثار، وما يُستحب فيها من الأعمال.",
        Price = 220.00m,
        CoverImage = "lataif_almaarif.jpg",
        Author = ibnRajab,
        Publisher = tafsirSeries,
        Category = tazkiyah,
        PublishDate = new DateTime(1380, 1, 1)
      }
    );

    await context.SaveChangesAsync();
  }
}
