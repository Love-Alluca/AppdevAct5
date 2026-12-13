using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

namespace SolidRefactoringLab

{
    //This class violates SRP and OCP
public interface IReportFormatter
        {
          string FormatReport();   
        }
public class PdfFormatter : IReportFormatter
        {
          public string FormatReport()
            {
                return "Formatting report as PDF...";
            }   
        }
public class WordFormatter : IReportFormatter
        {
          public string FormatReport()
            {
                return "Formatting report as Word...";
            }   
        }
public class PlainTextFormatter : IReportFormatter
        {
          public string FormatReport()
            {
                return "Formatting report as Plain Text...";
            }   
        }
    public class ReportManager
    {
        private readonly IReportFormatter _formatter;

        public ReportManager (IReportFormatter formatter)
        {
            _formatter = formatter;
        }
        
        public void GenerateReport()
        {
            _formatter.FormatReport();
        }
    }
    public class ReportSaver
        {
            public void SaveToFile(string filename)
            {
                Console.WriteLine($"Saving report data to {filename}...");
            }
        }
    class Program
{
    static void Main (string[] args)
    {
        IReportFormatter formatter = new PdfFormatterFormatter();

        ReportManager manager = new ReportManager(formatter);
        manager.GenerateReport();

        ReportSaver saver = new ReportSaver();
        saver.SaveToFile("Q1_Report.pdf");
    }
}

}
