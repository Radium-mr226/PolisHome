namespace WindowsFormsApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class servise_in_tarifs
    {
        [Key]
        public int id_service { get; set; }

        public int tarif_id { get; set; }

        public int additional_service_id { get; set; }

        public decimal cost { get; set; }

        public virtual additional_service additional_service { get; set; }

        public virtual tarifs tarifs { get; set; }
    }
}
