using AutoMapper;
using StudentProgress.Application.Common.Mappings;
using StudentProgress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.DTOs.Analytics
{
    public class ProgressTrendDTO
    {
        public DateTime Date {  get; set; }
        public float AvgCompletion { get; set; }
        public float AvgAssessmentScore { get; set; }
        public int StudentsActive { get; set; }
        public ProgressTrendDTO(DateTime date, float avgCompletion, float avgAssessmentScore, int studentsActive) 
        {
            Date = date;
            AvgCompletion = avgCompletion;
            AvgAssessmentScore = avgAssessmentScore;
            StudentsActive = studentsActive;
        }
    }
}
