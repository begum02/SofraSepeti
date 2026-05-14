namespace FooderaProject.Dtos.SSSDto
{
    public class GetSSSByIdDto
    {
        public string FaqId { get; set; }

        // Soru başlığı
        public string Question { get; set; }

        // Soru cevabı
        public string Answer { get; set; }

        // Yayında mı? (Admin panelden pasif yapılabilir)
        public bool IsActive { get; set; } = true;

        // Sitede hangi sırada görünecek?
        public int DisplayOrder { get; set; }

  
    }
}
