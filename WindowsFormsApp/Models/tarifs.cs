namespace WindowsFormsApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class tarifs
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public tarifs()
        {
            contracts = new HashSet<contracts>();
            servise_in_tarifs = new HashSet<servise_in_tarifs>();
        }

        [Key]
        public int id_tarif { get; set; }

        [Required]
        [StringLength(50)]
        public string tarif_name { get; set; }

        public decimal? tarif_defence { get; set; }

        public decimal tarif_cost { get; set; }

        public bool is_fire { get; set; }

        public bool is_water { get; set; }

        public bool is_steal { get; set; }

        public bool is_nature { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<contracts> contracts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<servise_in_tarifs> servise_in_tarifs { get; set; }
    }
}
