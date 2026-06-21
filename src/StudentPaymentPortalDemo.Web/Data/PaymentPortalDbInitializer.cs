using System;
using System.Collections.Generic;
using System.Data.Entity;
using StudentPaymentPortalDemo.Web.Models;

namespace StudentPaymentPortalDemo.Web.Data
{
    public class PaymentPortalDbInitializer : DropCreateDatabaseAlways<PaymentPortalContext>
    {
        protected override void Seed(PaymentPortalContext context)
        {
            var student = new Student
            {
                FullName = "Гордеев Олег Игоревич",
                GroupName = "ОБОз-42304МОрпо"
            };

            var contract = new Contract
            {
                ContractNumber = "СИН-2026/02-03-03-001",
                Student = student
            };

            var semesters = new List<Semester>
            {
                new Semester { Name = "Весенний семестр 2026" },
                new Semester { Name = "Осенний семестр 2026" },
                new Semester { Name = "Весенний семестр 2027" }
            };

            context.Students.Add(student);
            context.Contracts.Add(contract);
            context.Semesters.AddRange(semesters);
            context.SaveChanges();

            context.TuitionInvoices.Add(new TuitionInvoice
            {
                ContractId = contract.Id,
                SemesterId = semesters[0].Id,
                Amount = 85000m,
                Status = PaymentStatus.New,
                CreatedAt = DateTime.Now.AddDays(-10)
            });

            context.TuitionInvoices.Add(new TuitionInvoice
            {
                ContractId = contract.Id,
                SemesterId = semesters[1].Id,
                Amount = 90000m,
                Status = PaymentStatus.New,
                CreatedAt = DateTime.Now.AddDays(-5)
            });

            context.TuitionInvoices.Add(new TuitionInvoice
            {
                ContractId = contract.Id,
                SemesterId = semesters[2].Id,
                Amount = 95000m,
                Status = PaymentStatus.New,
                CreatedAt = DateTime.Now
            });

            context.SaveChanges();
        }
    }
}
