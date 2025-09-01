using AutoMapper;
using MediatR;
using StudentProgress.Application.Common.DTOs.Reports;
using StudentProgress.Application.Common.Specifications.Reports;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Reports.Query.ExportCSV
{
    public class ExportCSVQueryHandler : IRequestHandler<ExportCSVQuery, byte[]>
    {
        #region Field
        private readonly IGenericRepository<StudentProgresses> _repository;
        private readonly IMapper _mapper;
        #endregion
        #region Constructor
        public ExportCSVQueryHandler(IGenericRepository<StudentProgresses> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        #endregion
        #region Handler Function
        public async Task<byte[]> Handle(ExportCSVQuery request, CancellationToken cancellationToken)
        {
            var spec = new ExportCSVSpecification();
            var data = await _repository.GetAllWithSpecAsync(spec);
            if (!data.Any())
                return null;
            var dataDTO = _mapper.Map<List<ExportCSVDTO>>(data);
            var csv = GenerateCsv(dataDTO);
            return Encoding.UTF8.GetBytes(csv);
        }
        private string GenerateCsv(List<ExportCSVDTO> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Student Name,Grade,Subject,Completion %,Assessment Score,Last Activity");

            foreach (var row in data)
            {
                sb.AppendLine($"{row.StudentName},{row.Grade},{row.Subject},{row.CompletionPercentage},{row.AssessmentScore},{row.LastActivity:yyyy-MM-dd}");
            }

            return sb.ToString();
        }
        #endregion
    }
}
