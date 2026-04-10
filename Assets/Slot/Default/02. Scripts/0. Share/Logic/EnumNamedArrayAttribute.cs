using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnumNamedArrayAttribute : PropertyAttribute {

	public string[] names;
	public EnumNamedArrayAttribute(System.Type namesEnumType) {
		this.names = System.Enum.GetNames(namesEnumType);
	}

}
