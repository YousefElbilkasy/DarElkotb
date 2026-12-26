using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DarElkotb.Migrations
{
    /// <summary>
    /// Clears the first demo catalogue so CatalogueSeeder can add the current one at startup.
    /// It clears nothing if a row was added, edited or deleted since, because the ids then belong to real data.
    /// </summary>
    public partial class SeedIslamicBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF  (SELECT COUNT(*) FROM [Books]) = 5
                AND (SELECT COUNT(*) FROM [Authors]) = 6
                AND (SELECT COUNT(*) FROM [Publishers]) = 2
                AND (SELECT COUNT(*) FROM [Categories]) = 4
                AND NOT EXISTS (
                    SELECT [Id], [AuthorId], [CategoryId], [PublisherId], [CoverImage], [Description], [Price], [PublishDate], [Title] FROM [Books]
                    EXCEPT SELECT * FROM (VALUES
                        (1, 1, 2, 1, N'thlathat_osool.jpg', N'شرح مبسط لكتاب ثلاثة الأصول.', 35.00, CAST('1995-01-01' AS datetime2), N'شرح ثلاثة الأصول'),
                        (2, 2, 2, 2, N'wasitiyyah.jpg', N'كتاب في العقيدة الإسلامية.', 40.00, CAST('1318-01-01' AS datetime2), N'العقيدة الواسطية'),
                        (3, 3, 1, 1, N'zad_almaad.jpg', N'كتاب في السيرة والفقه.', 55.00, CAST('1350-01-01' AS datetime2), N'زاد المعاد في هدي خير العباد'),
                        (4, 4, 3, 2, N'salat_alnabi.jpg', N'شرح صفة صلاة النبي ﷺ.', 25.00, CAST('1969-01-01' AS datetime2), N'صفة صلاة النبي'),
                        (5, 5, 2, 1, N'ershad_etiqad.jpg', N'كتاب في العقيدة الصحيحة.', 30.00, CAST('2002-01-01' AS datetime2), N'الإرشاد إلى صحيح الاعتقاد')
                    ) AS [demo] ([Id], [AuthorId], [CategoryId], [PublisherId], [CoverImage], [Description], [Price], [PublishDate], [Title]))
                AND NOT EXISTS (
                    SELECT [Id], [Name] FROM [Authors]
                    EXCEPT SELECT * FROM (VALUES
                        (1, N'محمد بن صالح العثيمين'), (2, N'ابن تيمية'), (3, N'ابن القيم الجوزية'),
                        (4, N'محمد ناصر الدين الألباني'), (5, N'صالح الفوزان'), (6, N'ياسر البرهامي')
                    ) AS [demo] ([Id], [Name]))
                AND NOT EXISTS (
                    SELECT [Id], [Name] FROM [Publishers]
                    EXCEPT SELECT * FROM (VALUES (1, N'دار ابن الجوزي'), (2, N'دار السلام')) AS [demo] ([Id], [Name]))
                AND NOT EXISTS (
                    SELECT [Id], [Name] FROM [Categories]
                    EXCEPT SELECT * FROM (VALUES (1, N'فقه'), (2, N'عقيدة'), (3, N'حديث'), (4, N'تزكية')) AS [demo] ([Id], [Name]))
                BEGIN
                    DELETE FROM [Books];
                    DELETE FROM [Authors];
                    DELETE FROM [Publishers];
                    DELETE FROM [Categories];
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The schema did not change, and deleting catalogue rows here would take real books with them
        }
    }
}
