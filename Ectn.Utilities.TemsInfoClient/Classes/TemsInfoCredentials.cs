using System.Xml.Serialization;

namespace Ectn.Utilities.TemsInfo {

    /// <summary>
    /// Credentials for the authorization of Set messages in TEMS Recorder
    /// </summary>
    public class TemsInfoCredentials {

        #region Props

        /// <summary>
        /// User name used to authorize changes in TEMS Recorder requested by a Set message.
        /// When this propery is unassigned (NULL), the value from legacy property "UserLevel" is used as user name.
        /// </summary>
        [XmlElement]
        public string UserName {
            get;
            set;
        }

        /// <summary>
        /// User level used to authorize changes in TEMS Recorder requested by a Set message.
        /// This value is ignored when property "UserName" is assigned (not NULL).
        /// Default value: <seealso cref="TemsInfoUserLevel.Operator"/>
        /// </summary>
        [XmlElement]
        public TemsInfoUserLevel UserLevel {
            get;
            set;
        }

        /// <summary>
        /// Helper method to suppress property "UserLevel" in the XML output when "UserName" is set.
        /// </summary>
        public bool ShouldSerializeUserLevel() {
            return string.IsNullOrWhiteSpace(UserName);
        }

        /// <summary>
        /// Password to authorize changes in TEMS Recorder requested by a Set message.
        /// </summary>
        [XmlElement]
        public string Password {
            get;
            set;
        }

        #endregion Props

        /// <summary>
        /// Creates a <c>TemsInfoCredentials</c> with default user <seealso cref="TemsInfoUserLevel.Operator"/> and empty password.
        /// </summary>
        public TemsInfoCredentials() {
            UserLevel = TemsInfoUserLevel.Operator;
            Password = string.Empty;
        }
    }
}