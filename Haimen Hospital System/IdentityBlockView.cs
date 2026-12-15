using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class IdentityBlockView : UserControl
    {
        public IdentityBlockView()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        readonly public static Guid _userId = Guid.NewGuid();

        private Guid _identityUserId = _userId;
        private string _identityGender = "Male";
        private string _identityEmail = "example@gmail.com";
        private string _identityEthnicity = "European";
        private string _identityNationalID = "241-21443553423-11212-42";
        private string _identityAge = "26";
        private string _identityBirthday = "14/04/1999";

        private string _identityName = "Jacob";

        [Category("Data")]
        [Browsable(true)]
        [Description("Assigns a user ID value to the user")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public Guid UserId
        {
            get => _identityUserId;
            set
            {
                _identityUserId = value;
                lblIdentityUserId.Text = Convert.ToString(value);

            }
        }

        [Category("Data")]
        [Browsable(true)]
        [Description("Assigns a gender value to the user")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string Gender
        {
            get => _identityGender;
            set
            {
                _identityGender = value;
                lblIdentityGender.Text = Convert.ToString(value);

            }
        }
        [Category("Data")]
        [Browsable(true)]
        [Description("Assigns a mail value to the user")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string Email
        {
            get => _identityEmail;
            set
            {
                _identityEmail = value;
                lblIdentityEmail.Text = Convert.ToString(value);

            }
        }
        [Category("Data")]
        [Browsable(true)]
        [Description("Assigns an ethnicity value to the user")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string Ethnicity
        {
            get => _identityEthnicity;
            set
            {
                _identityEthnicity = value;
                lblIdentityEthnicity.Text = Convert.ToString(value);

            }
        }
        [Category("Data")]
        [Browsable(true)]
        [Description("Assigns a National ID value to the user")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string NationalID
        {
            get => _identityNationalID;
            set
            {
                _identityNationalID = value;
                lblIdentityNationalId.Text = Convert.ToString(value);

            }
        }
        [Category("Data")]
        [Browsable(true)]
        [Description("Assigns an age value to the user")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string Age
        {
            get => _identityAge;
            set
            {
                _identityAge = value;
                lblIdentityAge.Text = Convert.ToString(value);

            }
        }
        [Category("Data")]
        [Browsable(true)]
        [Description("Assigns a birthday value to the user")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string Birthday
        {
            get => _identityBirthday;
            set
            {
                _identityBirthday = value;
                lblIdentityBirthday.Text = Convert.ToString(value);

            }
        }
        [Category("Data")]
        [Browsable(true)]
        [Description("Assigns a name value to the user")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string UserName
        {
            get => _identityName;
            set
            {
                _identityName = value;
                lblIdentityName.Text = Convert.ToString(value);

            }
        }

        [Category("Appearance")]
        [Browsable(true)]
        [Editable(true)]
        [Description("Assigns an image to the picure box.")]
        [AllowNull]
        [DefaultValue(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public Image UserImage
        {
            get => picIdentityPhoto.Image;

            set
            {
                picIdentityPhoto.Image = value;
            }
        }

        [Category("Data")]
        [Browsable(true)]
        [DefaultValue("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Description("The short hospital code shown as the user ID, e.g. HMN-20418")]
        public string UserCode
        {
            get => lblIdentityUserId.Text;
            set => lblIdentityUserId.Text = value;
        }

        /// <summary>Shows a person's details in one call, so the role home pages can show who is signed in.</summary>
        public void ShowPerson(string name, string code, string nationalId, string gender, string age, string birthday, string email, string initials)
        {
            UserName = name; UserCode = code; NationalID = nationalId; Gender = gender;
            Age = age; Birthday = birthday; Email = email; Initials = initials;
        }

        /// <summary>Shows the signed-in user (real data from the database instead of the sample person).</summary>
        public void ShowUser(HaimenHospital.Core.Models.User user)
        {
            ShowPerson(user.Name, CodeOf(user.UserId), user.NationalId, OrNotStated(user.Gender), user.Age.ToString(),
                       user.Birthday.ToString("dd MMM yyyy"), user.Email, Avatar.InitialsOf(user.Name));
            Ethnicity = OrNotStated(user.Ethnicity);
            picIdentityPhoto.Image = null;   // real users have no photo yet, so their initials show instead of the designer's sample picture
        }

        /// <summary>An empty card, for before anyone has been looked up.</summary>
        public void ShowEmpty()
        {
            ShowPerson("—", "—", "—", "—", "—", "—", "—", "");
            Ethnicity = "—";
            picIdentityPhoto.Image = null;
        }

        /// <summary>The short code shown as the user ID: first letter + last four of the id (D0000000-...-000000000001 -> HMN-D0001).</summary>
        public static string CodeOf(Guid userId)
        {
            var id = userId.ToString("N").ToUpper();
            return "HMN-" + id[0] + id[^4..];
        }

        public static string OrNotStated(string value) => string.IsNullOrWhiteSpace(value) ? "Not stated" : value;

        [Category("Appearance")]
        [Browsable(true)]
        [DefaultValue("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Description("Initials shown in the round picture when there is no image.")]
        public string Initials
        {
            get => picIdentityPhoto.Initials;
            set => picIdentityPhoto.Initials = value;
        }
    }
}
