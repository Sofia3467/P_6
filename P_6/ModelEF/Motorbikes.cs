namespace P_6.ModelEF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Motorbikes
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        [StringLength(50)]
        public string Model { get; set; }

        public int BrandID { get; set; }

        public double? Price { get; set; }

        public int? Horsepower { get; set; }

        public double? Mileage { get; set; }

        public string Picture { get; set; }

        public virtual Brands Brands { get; set; }
    }
}
