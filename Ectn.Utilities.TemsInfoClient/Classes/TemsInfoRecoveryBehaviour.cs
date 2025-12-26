using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Ectn.Utilities.TemsInfo {

    public partial class TemsInfoRecoveryBehavior {

        #region Props

        /// <summary>
        /// Maximal number of messages the TEMS Info server should buffer when
        /// the connection is lost.
        /// 
        /// Default value: 300
        /// </summary>
        [XmlElement]
        public int? MessageCount {
            get;
            set;
        }

        /// <summary>
        /// Maximal age (seconds) of messages the TEMS Info server should
        /// buffer when the connection is lost.
        /// 
        /// Default value: 300 seconds
        /// </summary>
        [XmlElement]
        public float? MessageAge {
            get;
            set;
        }

        /// <summary>
        /// Only messages that pass through this filter are placed in a buffer
        /// when the connection is lost.
        /// 
        /// Default value: No message is buffered.
        /// </summary>
        [XmlElement]
        public TemsInfoMessageFilter MessageFilter {
            get;
            set;
        }

        #endregion Props

        public TemsInfoRecoveryBehavior() {
            MessageCount = 300;
            MessageAge = 300;
        }
    }
}