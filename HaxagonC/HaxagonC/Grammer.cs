using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HaxagonC
{
    internal class Grammer : DynamicObject
    {
        private dynamic Rammer = new Rammer();

        public Grammer()
        {
        }

        public override bool TrySetMember(SetMemberBinder binder, object value)
        {
            string text = new string(binder.Name.ToLower().Reverse().ToArray());
            text = char.ToUpper(text[0]) + text.Substring(1);

            Type type = Type.GetType("HaxagonC.Programmer");
            if (type == null)
            {
                try
                {
                    return ((dynamic)Rammer).TrySetMember(binder, value);
                }
                catch
                {
                    return false;
                }
            }

            MemberInfo[] member = type.GetMember(text);
            if (member.Length == 0)
            {
                try
                {
                    return ((dynamic)Rammer).TrySetMember(binder, value);
                }
                catch
                {
                    return false;
                }
            }

            MemberInfo memberInfo = member[0];
            if (memberInfo is PropertyInfo propertyInfo)
            {
                propertyInfo.SetValue(null, value);
            }
            else if (memberInfo is FieldInfo fieldInfo)
            {
                fieldInfo.SetValue(null, value);
            }
            else
            {
                return false;
            }

            return true;
        }
    }
}
