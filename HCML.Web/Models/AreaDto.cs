using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HCML.Mechanical.Calculator;

namespace HCML.Web.Models
{
    public class AreaDto
    {
        public AreaDto()
        {
            Platforms = new List<PlatformDto>();
        }
        public AreaDto(List<PlatformDto> platforms)
        {
            Platforms = platforms;
        }

        [Key]
        public int AreaId { get; set; }

        [Required]
        [MaxLength(250)]
        public string Name { get; set; }

        public List<PlatformDto> Platforms { get; private set; }

    }
}