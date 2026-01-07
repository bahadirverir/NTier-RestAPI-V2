using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EntityConfigurations.ApplicationContext
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.Job)
                .WithMany(j => j.Employees)
                .HasForeignKey(e => e.JobID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasData(
                new Employee { EmployeeID = 1, FirstName = "Bahadır", LastName = "Verir", Salary = 30000, Email = "bahadir.verir@example.com", DepartmentID = 3, JobID = 1 },
                new Employee { EmployeeID = 2, FirstName = "Hakan", LastName = "Yıldırım", Salary = 42000, Email = "hakan.yildirim@example.com", DepartmentID = 4, JobID = 4 },
                new Employee { EmployeeID = 3, FirstName = "Miyaw", LastName = "Miyawoğlu", Salary = 47500, Email = "miyaw.miyawoglu@example.com", DepartmentID = 2, JobID = 3 },
                new Employee { EmployeeID = 4, FirstName = "Burak", LastName = "Bozkurt", Salary = 28000, Email = "burak.bozkurt@example.com", DepartmentID = 3, JobID = 2 },
                new Employee { EmployeeID = 5, FirstName = "Furkan", LastName = "Nerse", Salary = 30000, Email = "furkan.nerse@example.com", DepartmentID = 3, JobID = 1 },
                new Employee { EmployeeID = 6, FirstName = "Yasin", LastName = "Burma", Salary = 35000, Email = "yasin.burma@example.com", DepartmentID = 4, JobID = 4 },
                new Employee { EmployeeID = 7, FirstName = "Baha", LastName = "Sağlam", Salary = 27500, Email = "baha.saglam@example.com", DepartmentID = 1, JobID = 5 },
                new Employee { EmployeeID = 8, FirstName = "Emre", LastName = "Aydın", Salary = 46000, Email = "emre.aydin@example.com", DepartmentID = 1, JobID = 12 },
                new Employee { EmployeeID = 9, FirstName = "Gökhan", LastName = "Kaya", Salary = 38000, Email = "gokhan.kaya@example.com", DepartmentID = 6, JobID = 7 },
                new Employee { EmployeeID = 10, FirstName = "Mehmet", LastName = "Öztürk", Salary = 42000, Email = "mehmet.ozturk@example.com", DepartmentID = 5, JobID = 6 },
                new Employee { EmployeeID = 11, FirstName = "İsmail", LastName = "Güven", Salary = 39000, Email = "ismail.guven@example.com", DepartmentID = 3, JobID = 2 },
                new Employee { EmployeeID = 12, FirstName = "Ayşe", LastName = "Kara", Salary = 52000, Email = "ayse.kara@example.com", DepartmentID = 10, JobID = 11 },
                new Employee { EmployeeID = 13, FirstName = "Zeynep", LastName = "Ekinci", Salary = 41000, Email = "zeynep.ekinci@example.com", DepartmentID = 9, JobID = 14 },
                new Employee { EmployeeID = 14, FirstName = "Serdar", LastName = "Turan", Salary = 48000, Email = "serdar.turan@example.com", DepartmentID = 3, JobID = 15 },
                new Employee { EmployeeID = 15, FirstName = "Hasan", LastName = "Demir", Salary = 37500, Email = "hasan.demir@example.com", DepartmentID = 1, JobID = 18 },
                new Employee { EmployeeID = 16, FirstName = "Seda", LastName = "Koç", Salary = 34000, Email = "seda.koc@example.com", DepartmentID = 6, JobID = 16 },
                new Employee { EmployeeID = 17, FirstName = "Deniz", LastName = "Büyük", Salary = 47000, Email = "deniz.buyuk@example.com", DepartmentID = 7, JobID = 8 },
                new Employee { EmployeeID = 18, FirstName = "Ali", LastName = "Şahin", Salary = 39000, Email = "ali.sahin@example.com", DepartmentID = 8, JobID = 9 },
                new Employee { EmployeeID = 19, FirstName = "Zeynep", LastName = "Can", Salary = 47000, Email = "zeynep.can@example.com", DepartmentID = 5, JobID = 17 },
                new Employee { EmployeeID = 20, FirstName = "Ömer", LastName = "Görkem", Salary = 46000, Email = "omer.gorkem@example.com", DepartmentID = 4, JobID = 13 },
                new Employee { EmployeeID = 21, FirstName = "Cem", LastName = "Yılmaz", Salary = 42000, Email = "cem.yilmaz@example.com", DepartmentID = 3, JobID = 19 },
                new Employee { EmployeeID = 22, FirstName = "Hüseyin", LastName = "Topal", Salary = 43000, Email = "huseyin.topal@example.com", DepartmentID = 3, JobID = 2 },
                new Employee { EmployeeID = 23, FirstName = "Özgür", LastName = "Balkaya", Salary = 55000, Email = "ozgur.balkaya@example.com", DepartmentID = 1, JobID = 5 },
                new Employee { EmployeeID = 24, FirstName = "Gül", LastName = "Aslan", Salary = 46000, Email = "gul.aslan@example.com", DepartmentID = 9, JobID = 20 },
                new Employee { EmployeeID = 25, FirstName = "Burcu", LastName = "Duman", Salary = 35000, Email = "burcu.duman@example.com", DepartmentID = 5, JobID = 6 },
                new Employee { EmployeeID = 26, FirstName = "Sefa", LastName = "Sarı", Salary = 52000, Email = "sefa.sari@example.com", DepartmentID = 10, JobID = 11 },
                new Employee { EmployeeID = 27, FirstName = "Neslihan", LastName = "Güzel", Salary = 42000, Email = "neslihan.guzel@example.com", DepartmentID = 4, JobID = 4 },
                new Employee { EmployeeID = 28, FirstName = "Murat", LastName = "Öztürk", Salary = 46000, Email = "murat.ozturk@example.com", DepartmentID = 1, JobID = 12 },
                new Employee { EmployeeID = 29, FirstName = "Emine", LastName = "Çelik", Salary = 43000, Email = "emine.celik@example.com", DepartmentID = 2, JobID = 3 },
                new Employee { EmployeeID = 30, FirstName = "Fatma", LastName = "Kocaoğlu", Salary = 48000, Email = "fatma.kocaoglu@example.com", DepartmentID = 3, JobID = 2 },
                new Employee { EmployeeID = 31, FirstName = "Bahadır", LastName = "Akdoğan", Salary = 44000, Email = "bahadir.akdogan@example.com", DepartmentID = 6, JobID = 16 },
                new Employee { EmployeeID = 32, FirstName = "Mert", LastName = "Özdemir", Salary = 47000, Email = "mert.ozdemir@example.com", DepartmentID = 7, JobID = 8 },
                new Employee { EmployeeID = 33, FirstName = "İrem", LastName = "Erdem", Salary = 42000, Email = "irem.erdem@example.com", DepartmentID = 8, JobID = 9 },
                new Employee { EmployeeID = 34, FirstName = "Fatih", LastName = "Duran", Salary = 50000, Email = "fatih.duran@example.com", DepartmentID = 5, JobID = 17 },
                new Employee { EmployeeID = 35, FirstName = "Büşra", LastName = "Arslan", Salary = 46000, Email = "busra.aslan@example.com", DepartmentID = 9, JobID = 14 },
                new Employee { EmployeeID = 36, FirstName = "Hakan", LastName = "Aksu", Salary = 49000, Email = "hakan.aksu@example.com", DepartmentID = 3, JobID = 19 },
                new Employee { EmployeeID = 37, FirstName = "Eda", LastName = "Aslan", Salary = 42000, Email = "eda.aslan@example.com", DepartmentID = 4, JobID = 13 },
                new Employee { EmployeeID = 38, FirstName = "Selim", LastName = "Kılıç", Salary = 43000, Email = "selim.kilic@example.com", DepartmentID = 10, JobID = 11 },
                new Employee { EmployeeID = 39, FirstName = "Cemre", LastName = "Çetin", Salary = 46000, Email = "cemre.cetin@example.com", DepartmentID = 1, JobID = 5 },
                new Employee { EmployeeID = 40, FirstName = "Berk", LastName = "Koç", Salary = 48000, Email = "berk.koc@example.com", DepartmentID = 2, JobID = 3 },
                new Employee { EmployeeID = 41, FirstName = "Sinem", LastName = "Yalçın", Salary = 45000, Email = "sinem.yalcin@example.com", DepartmentID = 2, JobID = 3 },
                new Employee { EmployeeID = 42, FirstName = "Tolga", LastName = "Demirtaş", Salary = 32000, Email = "tolga.demirtas@example.com", DepartmentID = 3, JobID = 1 },
                new Employee { EmployeeID = 43, FirstName = "Melis", LastName = "Özkan", Salary = 38000, Email = "melis.ozkan@example.com", DepartmentID = 6, JobID = 16 },
                new Employee { EmployeeID = 44, FirstName = "Kerem", LastName = "Akın", Salary = 29000, Email = "kerem.akin@example.com", DepartmentID = 1, JobID = 18 },
                new Employee { EmployeeID = 45, FirstName = "Derya", LastName = "Karataş", Salary = 47000, Email = "derya.karatas@example.com", DepartmentID = 5, JobID = 17 },
                new Employee { EmployeeID = 46, FirstName = "Barış", LastName = "Erdoğan", Salary = 44000, Email = "baris.erdogan@example.com", DepartmentID = 10, JobID = 11 },
                new Employee { EmployeeID = 47, FirstName = "Ebru", LastName = "Acar", Salary = 36000, Email = "ebru.acar@example.com", DepartmentID = 4, JobID = 13 },
                new Employee { EmployeeID = 48, FirstName = "Can", LastName = "Uysal", Salary = 31000, Email = "can.uysal@example.com", DepartmentID = 3, JobID = 15 },
                new Employee { EmployeeID = 49, FirstName = "Nazlı", LastName = "Özsoy", Salary = 42000, Email = "nazli.ozsoy@example.com", DepartmentID = 9, JobID = 14 },
                new Employee { EmployeeID = 50, FirstName = "Fırat", LastName = "Sarı", Salary = 48000, Email = "firat.sari@example.com", DepartmentID = 3, JobID = 19 },
                new Employee { EmployeeID = 51, FirstName = "Aylin", LastName = "Güney", Salary = 35000, Email = "aylin.guney@example.com", DepartmentID = 7, JobID = 8 },
                new Employee { EmployeeID = 52, FirstName = "Serkan", LastName = "Doğan", Salary = 41000, Email = "serkan.dogan@example.com", DepartmentID = 1, JobID = 12 },
                new Employee { EmployeeID = 53, FirstName = "Pelin", LastName = "Kaya", Salary = 47000, Email = "pelin.kaya@example.com", DepartmentID = 6, JobID = 7 },
                new Employee { EmployeeID = 54, FirstName = "Murat", LastName = "Şen", Salary = 45000, Email = "murat.sen@example.com", DepartmentID = 4, JobID = 13 },
                new Employee { EmployeeID = 55, FirstName = "Elif", LastName = "Çetin", Salary = 39000, Email = "elif.cetin@example.com", DepartmentID = 2, JobID = 3 },
                new Employee { EmployeeID = 56, FirstName = "Onur", LastName = "Demir", Salary = 30000, Email = "onur.demir@example.com", DepartmentID = 8, JobID = 9 },
                new Employee { EmployeeID = 57, FirstName = "İlker", LastName = "Yılmaz", Salary = 50000, Email = "ilker.yilmaz@example.com", DepartmentID = 5, JobID = 6 },
                new Employee { EmployeeID = 58, FirstName = "Selin", LastName = "Özdemir", Salary = 43000, Email = "selin.ozdemir@example.com", DepartmentID = 10, JobID = 11 },
                new Employee { EmployeeID = 59, FirstName = "Tuna", LastName = "Kılıç", Salary = 34000, Email = "tuna.kilic@example.com", DepartmentID = 1, JobID = 18 },
                new Employee { EmployeeID = 60, FirstName = "Damla", LastName = "Aydın", Salary = 46000, Email = "damla.aydin@example.com", DepartmentID = 9, JobID = 20 },
                new Employee { EmployeeID = 61, FirstName = "Eren", LastName = "Yücel", Salary = 39000, Email = "eren.yucel@example.com", DepartmentID = 3, JobID = 2 },
                new Employee { EmployeeID = 62, FirstName = "Sude", LastName = "Kara", Salary = 48000, Email = "sude.kara@example.com", DepartmentID = 4, JobID = 13 },
                new Employee { EmployeeID = 63, FirstName = "Bora", LastName = "Güneş", Salary = 42000, Email = "bora.gunes@example.com", DepartmentID = 6, JobID = 16 },
                new Employee { EmployeeID = 64, FirstName = "Merve", LastName = "Polat", Salary = 45000, Email = "merve.polat@example.com", DepartmentID = 7, JobID = 8 },
                new Employee { EmployeeID = 65, FirstName = "Cihan", LastName = "Yıldız", Salary = 41000, Email = "cihan.yildiz@example.com", DepartmentID = 8, JobID = 9 },
                new Employee { EmployeeID = 66, FirstName = "Arda", LastName = "Kurt", Salary = 37000, Email = "arda.kurt@example.com", DepartmentID = 2, JobID = 5 },
                new Employee { EmployeeID = 67, FirstName = "Dilan", LastName = "Şen", Salary = 44000, Email = "dilan.sen@example.com", DepartmentID = 7, JobID = 12 },
                new Employee { EmployeeID = 68, FirstName = "Emir", LastName = "Taş", Salary = 39000, Email = "emir.tas@example.com", DepartmentID = 5, JobID = 9 },
                new Employee { EmployeeID = 69, FirstName = "Yasemin", LastName = "Polat", Salary = 41000, Email = "yasemin.polat@example.com", DepartmentID = 8, JobID = 2 },
                new Employee { EmployeeID = 70, FirstName = "Kaan", LastName = "Çelik", Salary = 48000, Email = "kaan.celik@example.com", DepartmentID = 1, JobID = 17 },
                new Employee { EmployeeID = 71, FirstName = "Eylül", LastName = "Güler", Salary = 35000, Email = "eylul.guler@example.com", DepartmentID = 6, JobID = 3 },
                new Employee { EmployeeID = 72, FirstName = "Volkan", LastName = "Sever", Salary = 46000, Email = "volkan.sever@example.com", DepartmentID = 9, JobID = 20 },
                new Employee { EmployeeID = 73, FirstName = "Melike", LastName = "Kara", Salary = 42000, Email = "melike.kara@example.com", DepartmentID = 4, JobID = 6 },
                new Employee { EmployeeID = 74, FirstName = "Bora", LastName = "Demirtaş", Salary = 43000, Email = "bora.demirtas@example.com", DepartmentID = 3, JobID = 1 },
                new Employee { EmployeeID = 75, FirstName = "Selin", LastName = "Er", Salary = 39000, Email = "selin.er@example.com", DepartmentID = 2, JobID = 7 },
                new Employee { EmployeeID = 76, FirstName = "Cemal", LastName = "Karaca", Salary = 47000, Email = "cemal.karaca@example.com", DepartmentID = 10, JobID = 11 },
                new Employee { EmployeeID = 77, FirstName = "Aysu", LastName = "Dönmez", Salary = 45000, Email = "aysu.donmez@example.com", DepartmentID = 5, JobID = 8 },
                new Employee { EmployeeID = 78, FirstName = "Kerim", LastName = "Turan", Salary = 38000, Email = "kerim.turan@example.com", DepartmentID = 6, JobID = 14 },
                new Employee { EmployeeID = 79, FirstName = "Hira", LastName = "Arı", Salary = 42000, Email = "hira.ari@example.com", DepartmentID = 7, JobID = 16 },
                new Employee { EmployeeID = 80, FirstName = "Tunç", LastName = "Öz", Salary = 36000, Email = "tunc.oz@example.com", DepartmentID = 3, JobID = 19 },
                new Employee { EmployeeID = 81, FirstName = "Naz", LastName = "Ercan", Salary = 47000, Email = "naz.ercan@example.com", DepartmentID = 8, JobID = 9 },
                new Employee { EmployeeID = 82, FirstName = "Baran", LastName = "Kaya", Salary = 43000, Email = "baran.kaya@example.com", DepartmentID = 4, JobID = 13 },
                new Employee { EmployeeID = 83, FirstName = "Derya", LastName = "Yılmaz", Salary = 40000, Email = "derya.yilmaz@example.com", DepartmentID = 1, JobID = 18 },
                new Employee { EmployeeID = 84, FirstName = "Feyza", LastName = "Uslu", Salary = 49000, Email = "feyza.uslu@example.com", DepartmentID = 9, JobID = 20 },
                new Employee { EmployeeID = 85, FirstName = "Mete", LastName = "Öner", Salary = 46000, Email = "mete.oner@example.com", DepartmentID = 2, JobID = 12 },
                new Employee { EmployeeID = 86, FirstName = "Sena", LastName = "Çetin", Salary = 37000, Email = "sena.cetin@example.com", DepartmentID = 6, JobID = 16 },
                new Employee { EmployeeID = 87, FirstName = "Ozan", LastName = "Kurtuluş", Salary = 45000, Email = "ozan.kurtulus@example.com", DepartmentID = 5, JobID = 5 },
                new Employee { EmployeeID = 88, FirstName = "Ela", LastName = "Sarı", Salary = 42000, Email = "ela.sari@example.com", DepartmentID = 3, JobID = 2 },
                new Employee { EmployeeID = 89, FirstName = "Levent", LastName = "Polat", Salary = 48000, Email = "levent.polat@example.com", DepartmentID = 7, JobID = 8 },
                new Employee { EmployeeID = 90, FirstName = "Mina", LastName = "Özkan", Salary = 41000, Email = "mina.ozkan@example.com", DepartmentID = 8, JobID = 3 },
                new Employee { EmployeeID = 91, FirstName = "Fırat", LastName = "Demirci", Salary = 44000, Email = "firat.demirci@example.com", DepartmentID = 1, JobID = 6 },
                new Employee { EmployeeID = 92, FirstName = "Cansu", LastName = "Acar", Salary = 39000, Email = "cansu.acar@example.com", DepartmentID = 2, JobID = 14 },
                new Employee { EmployeeID = 93, FirstName = "Yigit", LastName = "Aksoy", Salary = 47000, Email = "yigit.aksoy@example.com", DepartmentID = 10, JobID = 11 },
                new Employee { EmployeeID = 94, FirstName = "İlayda", LastName = "Koç", Salary = 43000, Email = "ilayda.koc@example.com", DepartmentID = 4, JobID = 7 },
                new Employee { EmployeeID = 95, FirstName = "Serhat", LastName = "Güzel", Salary = 40000, Email = "serhat.guzel@example.com", DepartmentID = 3, JobID = 1 },
                new Employee { EmployeeID = 96, FirstName = "Aslı", LastName = "Yıldırım", Salary = 46000, Email = "asli.yildirim@example.com", DepartmentID = 6, JobID = 16 },
                new Employee { EmployeeID = 97, FirstName = "Tunahan", LastName = "Eren", Salary = 42000, Email = "tunahan.eren@example.com", DepartmentID = 5, JobID = 9 },
                new Employee { EmployeeID = 98, FirstName = "Selma", LastName = "Arslan", Salary = 45000, Email = "selma.arslan@example.com", DepartmentID = 7, JobID = 12 },
                new Employee { EmployeeID = 99, FirstName = "Barış", LastName = "Demir", Salary = 37000, Email = "baris.demir@example.com", DepartmentID = 8, JobID = 18 },
                new Employee { EmployeeID = 100, FirstName = "Ece", LastName = "Kara", Salary = 48000, Email = "ece.kara@example.com", DepartmentID = 9, JobID = 20 }
            );
        }
    }
}