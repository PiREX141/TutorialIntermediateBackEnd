using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace TutorialIntermediateBackEnd.Entities
{
    internal partial class TutorialBackendContext :DbContext
    {
        public TutorialBackendContext(DbContextOptions<TutorialBackendContext> options) : base(options)
        {
        }
    }
}
