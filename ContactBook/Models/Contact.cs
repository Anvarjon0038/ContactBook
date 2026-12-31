using System.ComponentModel.DataAnnotations;

namespace ContactBook.Models;

public class Contact
{
    public int id { get; set; }
    
    [Required(ErrorMessage = "Введите имя")]
    public string firstName { get; set; }
    
    [Required(ErrorMessage = "Введите фамилию")]
    public string lastName { get; set; }
    
    [Required(ErrorMessage="Введите номер телефона")]
    [Phone(ErrorMessage = "Неккоректный номер телефона")]
    public string phone { get; set; }
    
    public DateTime Cr_at { get; set; }
}