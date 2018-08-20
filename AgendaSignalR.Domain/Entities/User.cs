using System.ComponentModel.DataAnnotations;
using AgendaSignalR.Resources;
using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgendaSignalR.Domain.Entities
{
    //[Bind(Exclude = "isAdmin")]
    public class user
    {
        [HiddenInput(DisplayValue = false)]
        [Column("id")]
        public int ID { get; set; }

        [Display(Name = "userName", ResourceType = typeof(Users))]
        [Required(ErrorMessageResourceName = "userNameRequiredMsg", ErrorMessageResourceType = typeof(Users))]
        [StringLength(20, ErrorMessageResourceName = "userNameMaxLengthMsg", ErrorMessageResourceType = typeof(Users))]
        [Remote("IsUsernameAvailable", "Users", AdditionalFields = "ID")]
        public string username { get; set; }

        [Display(Name = "userPassword", ResourceType = typeof(Users))]
        [Required(ErrorMessageResourceName = "userPasswordRequiredMsg", ErrorMessageResourceType = typeof(Users))]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessageResourceName = "userPasswordMaxLengthMsg", ErrorMessageResourceType = typeof(Users), MinimumLength = 6)]
        public string password { get; set; }

        [Display(Name = "userEmail", ResourceType = typeof(Users))]
        [Required(ErrorMessageResourceName = "userEmailRequiredMsg", ErrorMessageResourceType = typeof(Users))]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessageResourceName = "userEmailRegExMsg", ErrorMessageResourceType = typeof(Users))]
        [StringLength(100, ErrorMessageResourceName = "userEmailMaxLengthMsg", ErrorMessageResourceType = typeof(Users))]
        [Remote("IsEmailAvailable", "Users", AdditionalFields = "ID")]
        public string email { get; set; }


        //[Display(Name = "userFriends", ResourceType = typeof(Users))]
        //public List<friend> friends { get; set; }

        [DisplayName("Is admin?")]
        public bool isAdmin { get; set; }

        //[UIHint("Enum")]
        //viewData.modelmetadata.additionalvalues.containskey("renderlist")
        //[AdditionalMetadata("RenderList", "true")]
        public Role Role { get; set; }

        public void CopyFrom(user user)
        {
            username = user.username;
            password = user.password;
            email = user.email;
        }
    }

    public enum Role
    {
        Admin,
        User,
        Guest
    }
}
