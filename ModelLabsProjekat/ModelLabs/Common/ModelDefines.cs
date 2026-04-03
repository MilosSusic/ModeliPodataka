using System;
using System.Collections.Generic;
using System.Text;

namespace FTN.Common
{
	
	public enum DMSType : short
	{		
		MASK_TYPE							= unchecked((short)0xFFFF),

		TERMINAL                            =0x0001,
		MEASUREMENT                         =0x0002,
		CONECTIVITYNODE                     =0x0003,
		EQUIPMENTCONTAINER                  =0x0004,
		TOPOLOGICALNODE                     =0x0005,
		SWITCH                              =0x0006,
	}

    [Flags]
	public enum ModelCode : long
	{
		IDOBJ								= 0x1000000000000000,
		IDOBJ_GID							= 0x1000000000000104,  //gid to je njihov
		IDOBJ_ALIASNAME                     = 0x1000000000000207,  //znaci string 07
		IDOBJ_MRID                          = 0x1000000000000307,
		IDOBJ_NAME                          = 0x1000000000000407,


		POWERSR                             = 0x1100000000000000, //prva nasledjuje id obj nema atributa
		POWERSR_MEASUREMENTS                = 0x1100000000000119, //nema klasicnih atributa ali ima listu referenci


	    MEASUREMENT                         = 0x1200000000020000,  //druga nasledjuje idobj,nema atributa
		MEASUREMENT_POWERSR                 = 0x1200000000020109,  //ima obicnu referencu,upisali smo redni broj atributa
		MEASUREMENT_TERMINAL                = 0x1200000000020209,  //ima obicnu referencu na terminal,upisali smo redni broj atributa


		TERMINAL                            = 0x1300000000010000,  //treca nasledjuje idobj
		TERMINAL_MEASUREMENTS               = 0x1300000000010119,  //ima listu refernci na measurements
		TERMINAL_CONECTIVITYNODE            = 0x1300000000010209,  //ima obicnu referencu na conectivitynode
		TERMINAL_CONDUCTINGEQUIPMENT        = 0x1300000000010309,  //ima obicnu referencu na conductingequipment

        CONECTIVITYNODE                     = 0x1400000000030000,  //cetvrta nasledjuje idobj
        CONECTIVITYNODE_TERMINALS           = 0x1400000000030119,  //ovo je lista referenci terminala
		CONECTIVITYNODE_CONNECTIVITYNC      = 0x1400000000030209,  //ovo je referenca conectivitynode 
		CONECTIVITYNODE_TOPLOGICALN         = 0x1400000000030309,  //ovo je referenca topologicalnode

		TOPOLOGICALNODE                     = 0x1500000000050000,  //peta nasledjuje idobj
		TOPOLOGICALNODE_CONNECTIVITYNS      = 0x1500000000050119,  //ima listu referenci conectivitynodes 


		CONNECTIVITYNC                      = 0x1110000000000000,  //prva nasledjuje powersr,nema atributa
		CONNECTIVITYNC_CONECTIVITYNODES     = 0x1110000000000119,  //ima listu referenci conectivitynodes

		EQUIPMENT                           = 0x1120000000000000,   //druga nasledjuje powersr 
		EQUIPMENT_EQUIPMENTCONTAINER        = 0x1120000000000109,   //ima referencu na equipmentcontainer 
		EQUIPMENT_AGGREGATE                 = 0x1120000000000201,   //trebalo bi da je boolean isto sto i bool
		EQUIPMENT_NISERVICE                 = 0x1120000000000301,

		EQUIPMENTCONTAINER                  = 0x1111000000040000,   //jedina nasledjuje connectivitync
		EQUIPMENTCONTAINER_EQUIPMENTS       = 0x1111000000040119,    //ima listu referenci na equipments 

		CONDUCTINGEQUIPMENT                 = 0x1121000000000000,
		CONDUCTINGEQUIPMENT_TERMINALS       = 0x1121000000000119,  //ima listu refernci terminala

        SWITCH                              = 0x1121100000060000,   //ovo je klasa i onda redamo njene atribute
        SWITCH_NORMALOPEN                   = 0x1121100000060101,
		SWITCH_RATEDCURRENT                 = 0x1121100000060205,
		SWITCH_RETAINED                     = 0x1121100000060301,
		SWITCH_ONCOUNT                      = 0x1121100000060403,  //promjenili smo na int32
		SWITCH_ONDATE                       = 0x1121100000060508,
    }

    [Flags]
	public enum ModelCodeMask : long
	{
		MASK_TYPE			 = 0x00000000ffff0000,
		MASK_ATTRIBUTE_INDEX = 0x000000000000ff00,
		MASK_ATTRIBUTE_TYPE	 = 0x00000000000000ff,

		MASK_INHERITANCE_ONLY = unchecked((long)0xffffffff00000000),
		MASK_FIRSTNBL		  = unchecked((long)0xf000000000000000),
		MASK_DELFROMNBL8	  = unchecked((long)0xfffffff000000000),		
	}																		
}


