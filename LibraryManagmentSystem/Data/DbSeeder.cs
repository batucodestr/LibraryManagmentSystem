using LibraryManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagmentSystem.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(LibraryDBContext db)
    {
        // Veritabanında zaten veri varsa hiçbir şey yapma
        if (await db.Authors.AnyAsync())
            return;

        // Yazarlar
        var dostoyevski = new Author { FullName = "Fyodor Dostoyevski", BirthYear = 1821 };
        var pamuk = new Author { FullName = "Orhan Pamuk", BirthYear = 1952 };
        var christie = new Author { FullName = "Agatha Christie", BirthYear = 1890 };

        // Kategoriler
        var roman = new Category { Name = "Roman" };
        var klasik = new Category { Name = "Klasik" };
        var polisiye = new Category { Name = "Polisiye" };

        // Kitaplar (ilişkileri nesnelerle kuruyoruz, id yazmaya gerek yok)
        var sucVeCeza = new Book
        {
            Title = "Suç ve Ceza",
            ISBN = "9789750719387",
            PublishedYear = 1866,
            Stock = 1,
            Author = dostoyevski,
            Categories = { roman, klasik }
        };
        var karamazov = new Book
        {
            Title = "Karamazov Kardeşler",
            ISBN = "9789750738609",
            PublishedYear = 1880,
            Stock = 5,
            Author = dostoyevski,
            Categories = { roman, klasik }
        };
        var masumiyet = new Book
        {
            Title = "Masumiyet Müzesi",
            ISBN = "9789750826337",
            PublishedYear = 2008,
            Stock = 3,
            Author = pamuk,
            Categories = { roman }
        };
        var benimAdim = new Book
        {
            Title = "Benim Adım Kırmızı",
            ISBN = "9789750826344",
            PublishedYear = 1998,
            Stock = 4,
            Author = pamuk,
            Categories = { roman, polisiye }
        };
        var dogu = new Book
        {
            Title = "Doğu Ekspresinde Cinayet",
            ISBN = "9789750511233",
            PublishedYear = 1934,
            Stock = 10,
            Author = christie,
            Categories = { polisiye, klasik }
        };

        // Üyeler
        var ali = new Member { FullName = "Ali Yılmaz", Email = "ali@mail.com", PhoneNumber = "05551112233" };
        var ayse = new Member { FullName = "Ayşe Kaya", Email = "ayse@mail.com" };
        var mehmet = new Member { FullName = "Mehmet Demir", Email = "mehmet@mail.com" };

        // Ödünçler
        var now = DateTime.UtcNow;
        var loans = new List<Loan>
        {
            // Ayşe'nin normal aktif ödüncü
            new() { Book = karamazov, Member = ayse, LoanDate = now.AddDays(-3), DueDate = now.AddDays(11) },

            // Mehmet'in süresi geçmiş ödüncü (gecikme kuralını test etmek için)
            new() { Book = dogu, Member = mehmet, LoanDate = now.AddDays(-30), DueDate = now.AddDays(-16) },

            // Ali'nin iade edilmiş eski ödüncü
            new() { Book = masumiyet, Member = ali, LoanDate = now.AddDays(-20), DueDate = now.AddDays(-6), ReturnDate = now.AddDays(-8) }
        };

        // Aktif ödünçler stoktan düşmüş olmalı
        karamazov.Stock--;
        dogu.Stock--;

        db.AddRange(sucVeCeza, karamazov, masumiyet, benimAdim, dogu);
        db.AddRange(ali, ayse, mehmet);
        db.Loans.AddRange(loans);

        await db.SaveChangesAsync();
    }
}