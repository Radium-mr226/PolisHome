namespace WindowsFormsApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class contracts
    {
        [Key]
        public int id_contract { get; set; }

        public int tarif_id { get; set; }

        public int user_id { get; set; }

        [Column(TypeName = "date")]
        public DateTime contract_date { get; set; }

        public int during { get; set; }

        public decimal total_cost { get; set; }

        public virtual tarifs tarifs { get; set; }

        public virtual users users { get; set; }
    }
}
