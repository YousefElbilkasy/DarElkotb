using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DarElkotb.Migrations
{
    /// <inheritdoc />
    public partial class SeedIslamicBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "يحيى بن شرف النووي، إمام في الفقه والحديث من بلدة نوى بحوران. توفي سنة 676هـ.", "الإمام النووي", "annawawi.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "إسماعيل بن عمر بن كثير، مفسر ومحدث ومؤرخ عاش في دمشق. توفي سنة 774هـ.", "الحافظ ابن كثير", "ibn_kathir.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "محمد بن إسماعيل، إمام المحدثين، وُلد في بخارى ورحل في طلب الحديث إلى أقطار كثيرة. توفي سنة 256هـ.", "الإمام البخاري", "albukhari.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "عبد الملك بن هشام، عالم بالأنساب واللغة وأخبار العرب، عاش في مصر. توفي في أوائل القرن الثالث الهجري.", "ابن هشام", "ibn_hisham.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "أحمد بن عبد الحليم، عالم مجتهد وُلد في حران وعاش في دمشق، وله مؤلفات كثيرة في العقيدة والفقه. توفي سنة 728هـ.", "شيخ الإسلام ابن تيمية", "ibn_taymiyyah.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "محمد بن أبي بكر، تلميذ ابن تيمية، كتب في الفقه والسيرة وأعمال القلوب. توفي سنة 751هـ.", "ابن قيم الجوزية", "ibn_alqayyim.jpg" });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Bio", "Name", "ProfileImage" },
                values: new object[,]
                {
                    { 7, "أحمد بن علي بن حجر، حافظ عصره وصاحب «فتح الباري». توفي بالقاهرة سنة 852هـ.", "ابن حجر العسقلاني", "ibn_hajar.jpg" },
                    { 8, "موفق الدين عبد الله بن أحمد، من كبار فقهاء الحنابلة. توفي بدمشق سنة 620هـ.", "ابن قدامة المقدسي", "ibn_qudamah.jpg" },
                    { 9, "إمام دار الهجرة، وإليه يُنسب المذهب المالكي. توفي بالمدينة المنورة سنة 179هـ.", "الإمام مالك بن أنس", "malik.jpg" },
                    { 10, "أبو الفرج عبد الرحمن بن علي، واعظ ومؤرخ وفقيه من بغداد، ومن أكثر العلماء تأليفًا. توفي سنة 597هـ.", "ابن الجوزي", "ibn_aljawzi.jpg" },
                    { 11, "محمد بن إدريس، إليه يُنسب المذهب الشافعي، ومن أوائل من صنف في أصول الفقه. توفي بمصر سنة 204هـ.", "الإمام الشافعي", "ashshafii.jpg" },
                    { 12, "عبد الرحمن بن أحمد، محدث وفقيه عاش في دمشق. توفي سنة 795هـ.", "ابن رجب الحنبلي", "ibn_rajab.jpg" }
                });

            // EF scaffolds this insert after the book updates, but a book already points at the new publisher.
            migrationBuilder.InsertData(
                table: "Publishers",
                columns: new[] { "Id", "Address", "ContactEmail", "Description", "IconImage", "Name" },
                values: new object[] { 3, "القاهرة، مصر", "tafsir@example.com", "كتب في تفسير القرآن الكريم وأعمال القلوب.", "", "سلسلة التفسير والتزكية" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CategoryId", "CoverImage", "Description", "Price", "PublishDate", "Title" },
                values: new object[] { 1, "riyad_alsalihin.jpg", "من أكثر كتب الحديث انتشارًا في بيوت المسلمين. انتقى فيه الإمام النووي أحاديث في الأخلاق والآداب والعبادات، وصدّر كثيرًا من أبوابه بآيات من القرآن الكريم، فجاء رفيقًا يوميًا للقراءة والتربية.", 180.00m, new DateTime(1271, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "رياض الصالحين" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CoverImage", "Description", "Price", "PublishDate", "PublisherId", "Title" },
                values: new object[] { "tafsir_ibn_kathir.jpg", "من أشهر كتب التفسير بالمأثور. يفسر ابن كثير القرآن بالقرآن، ثم بالسنة، ثم بأقوال الصحابة والتابعين، بعبارة واضحة جعلته مرجعًا لطالب العلم والقارئ معًا.", 650.00m, new DateTime(1370, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "تفسير القرآن العظيم" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CoverImage", "Description", "Price", "PublishDate", "Title" },
                values: new object[] { "sahih_albukhari.jpg", "أصح الكتب بعد كتاب الله عند جمهور أهل العلم. انتقى الإمام البخاري أحاديثه بشروط دقيقة على مدى سنوات طويلة، ورتبها على أبواب الإيمان والعبادات والمعاملات والآداب.", 520.00m, new DateTime(846, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "صحيح البخاري" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CoverImage", "Description", "Price", "PublishDate", "PublisherId", "Title" },
                values: new object[] { "sirat_ibn_hisham.jpg", "من أقدم ما وصلنا في سيرة النبي ﷺ. هذّب فيه ابن هشام سيرة ابن إسحاق، فيصحب القارئ من مكة قبل البعثة إلى الهجرة وما بعدها في المدينة المنورة.", 390.00m, new DateTime(828, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "السيرة النبوية" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CategoryId", "CoverImage", "Description", "Price", "PublishDate", "PublisherId", "Title" },
                values: new object[] { 4, "aqidah_wasitiyyah.jpg", "رسالة مختصرة في عقيدة أهل السنة والجماعة، كتبها شيخ الإسلام ابن تيمية إجابة لطلب أحد قضاة واسط. من أكثر المتون التي تناولها العلماء بالشرح والتدريس.", 75.00m, new DateTime(1298, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "العقيدة الواسطية" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "حديث");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "تفسير");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "سيرة");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "عقيدة");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 5, "فقه" },
                    { 6, "تزكية" }
                });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "ContactEmail", "Description", "IconImage", "Name" },
                values: new object[] { "القاهرة، مصر", "sunnah@example.com", "إصدارات في الحديث الشريف والسيرة النبوية.", "", "سلسلة السنة والسيرة" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ContactEmail", "Description", "IconImage", "Name" },
                values: new object[] { "fiqh@example.com", "متون ومراجع في الفقه وأصوله والعقيدة.", "", "سلسلة الفقه والعقيدة" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "CategoryId", "CoverImage", "Description", "Price", "PublishDate", "PublisherId", "Title" },
                values: new object[,]
                {
                    { 6, 6, 6, "madarij_alsalikin.jpg", "رحلة في منازل القلوب من اليقظة والتوبة إلى المحبة. يشرح فيه ابن القيم كتاب «منازل السائرين» للهروي، ويجمع بين عمق العلم ورقة الموعظة.", 340.00m, new DateTime(1340, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "مدارج السالكين" },
                    { 7, 7, 1, "bulugh_almaram.jpg", "مختصر جمع أصول الأدلة الحديثية للأحكام الفقهية، مع ذكر من أخرج الحديث وبيان درجته في كثير من المواضع. متن أساسي لطلاب الفقه والحديث.", 160.00m, new DateTime(1425, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "بلوغ المرام" },
                    { 8, 8, 5, "almughni.jpg", "موسوعة في الفقه المقارن شرح بها ابن قدامة مختصر الخرقي. يعرض المسألة وأقوال الأئمة وأدلتهم ثم يرجح بينها، فصار من أهم مراجع الفقه الإسلامي.", 890.00m, new DateTime(1210, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "المغني" },
                    { 9, 9, 1, "almuwatta.jpg", "من أقدم كتب الحديث والفقه التي وصلتنا. جمع فيه الإمام مالك أحاديث النبي ﷺ وآثار الصحابة والتابعين وعمل أهل المدينة.", 240.00m, new DateTime(770, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "الموطأ" },
                    { 10, 10, 6, "sayd_alkhatir.jpg", "خواطر قيّدها ابن الجوزي كلما سنحت له: في النفس والعلم واغتنام الوقت ومحاسبة الذات. فصول قصيرة تُقرأ في دقائق ويبقى أثرها طويلًا.", 170.00m, new DateTime(1190, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "صيد الخاطر" },
                    { 11, 11, 5, "arrisalah.jpg", "من أوائل ما صُنف في علم أصول الفقه. يضع فيه الإمام الشافعي قواعد الاستدلال بالكتاب والسنة والإجماع والقياس، بلغة عربية بليغة.", 210.00m, new DateTime(815, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "الرسالة" },
                    { 12, 12, 6, "lataif_almaarif.jpg", "رفيق المسلم على مدار العام. يتتبع ابن رجب شهور السنة ومواسمها، ويذكر ما ورد في فضائلها من الأحاديث والآثار، وما يُستحب فيها من الأعمال.", 220.00m, new DateTime(1380, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "لطائف المعارف" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "عالم سعودي وفقيه وأستاذ جامعي.", "محمد بن صالح العثيمين", "othaymeen.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "عالم مسلم مجتهد وفقيه ومفسر.", "ابن تيمية", "default.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "عالم مسلم وفقيه ومفسر.", "ابن القيم الجوزية", "default.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "محدث وفقيه سوري.", "محمد ناصر الدين الألباني", "albani.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "عالم سعودي وعضو هيئة كبار العلماء.", "صالح الفوزان", "fawzan.jpg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Bio", "Name", "ProfileImage" },
                values: new object[] { "عالم مصري ودكتور أطفال.", "ياسر البرهامي", "borhamy.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CategoryId", "CoverImage", "Description", "Price", "PublishDate", "Title" },
                values: new object[] { 2, "thlathat_osool.jpg", "شرح مبسط لكتاب ثلاثة الأصول.", 35.00m, new DateTime(1995, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "شرح ثلاثة الأصول" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CoverImage", "Description", "Price", "PublishDate", "PublisherId", "Title" },
                values: new object[] { "wasitiyyah.jpg", "كتاب في العقيدة الإسلامية.", 40.00m, new DateTime(1318, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "العقيدة الواسطية" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CoverImage", "Description", "Price", "PublishDate", "Title" },
                values: new object[] { "zad_almaad.jpg", "كتاب في السيرة والفقه.", 55.00m, new DateTime(1350, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "زاد المعاد في هدي خير العباد" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CoverImage", "Description", "Price", "PublishDate", "PublisherId", "Title" },
                values: new object[] { "salat_alnabi.jpg", "شرح صفة صلاة النبي ﷺ.", 25.00m, new DateTime(1969, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "صفة صلاة النبي" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CategoryId", "CoverImage", "Description", "Price", "PublishDate", "PublisherId", "Title" },
                values: new object[] { 2, "ershad_etiqad.jpg", "كتاب في العقيدة الصحيحة.", 30.00m, new DateTime(2002, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "الإرشاد إلى صحيح الاعتقاد" });

            // Deleted only after the books stop pointing at it.
            migrationBuilder.DeleteData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "فقه");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "عقيدة");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "حديث");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "تزكية");

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "ContactEmail", "Description", "IconImage", "Name" },
                values: new object[] { "الرياض، السعودية", "info@ibnaljawzi.com", "دار نشر إسلامية سعودية.", "ibnaljawzi.png", "دار ابن الجوزي" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ContactEmail", "Description", "IconImage", "Name" },
                values: new object[] { "info@daralsalam.com", "دار نشر إسلامية مصرية.", "daralsalam.png", "دار السلام" });
        }
    }
}
