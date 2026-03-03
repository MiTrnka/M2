using System.ComponentModel.DataAnnotations;

namespace kCollectMobileClient.Database.Entities;

public class Language
{
    [Key]
    public int Id { get; set; }

    public string ISOCode { get; set; }

    public string Name { get; set; }
}