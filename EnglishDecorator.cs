using System;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public class EnglishDecorator : EmployeeDecorator
    {
        public string CertificateName { get; set; }
        public string CertificateDate { get; set; }

        public EnglishDecorator(Employee employee, string certificateName, string certificateDate)
            : base(employee)
        {
            CertificateName = certificateName;
            CertificateDate = certificateDate;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $", Английский Intermediate (сертификат: {CertificateName}, дата: {CertificateDate})";
        }
    }
}
