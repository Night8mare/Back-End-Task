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
    public class ClassSummaryDTO
    {
        public Grade Grade { get; set; }
        public float AverageCompletionPercentage { get; set; }
        public float AveragePerformanceScore {  get; set; }
        public float AverageTimeSpentHours {  get; set; }
        public float AverageAssignmentCompletionRate {  get; set; }
        public float AverageAssessmentScore {  get; set; }
        public ClassSummaryDTO(Grade grade, float averageCompletionPercentage, float averagePerformanceScore,
            float averageTimeSpentHours, float averageAssignmentCompletionRate, float averageAssessmentScore)
        {
            Grade = grade;
            AverageCompletionPercentage = averageCompletionPercentage;
            AveragePerformanceScore = averagePerformanceScore;
            AverageTimeSpentHours = averageTimeSpentHours;
            AverageAssignmentCompletionRate = averageAssignmentCompletionRate;
            AverageAssessmentScore = averageAssessmentScore;
        }
    }
}
