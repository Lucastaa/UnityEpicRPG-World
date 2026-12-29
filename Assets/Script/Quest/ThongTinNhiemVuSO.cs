using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "ThongTinNhiemVuSO", menuName = "ScriptableObjects/ThongTinNhiemVuSO", order = 1)]
// Tạo một asset menu
public class ThongTinNhiemVuSO : ScriptableObject
{
// Sửa tên lại thành thông tin nhiệm vụ scriptable object
    [field: SerializeField] public string id { get; private set; }
	// mã

    [Header("Tổng quát")]
    [FormerlySerializedAs("displayName")] public string tenHienThi;
	// đổi displayName

    [Header("Yêu cầu cần thiết")]
    [FormerlySerializedAs("levelRequirement")] public int capdoCanThiet;
	// đổi levelRequirement
    public ThongTinNhiemVuSO[] questPrerequisites;
	// Cần đổi questPrerequisites

    [Header("Các bước")]
    [FormerlySerializedAs("questStepPrefabs")] public GameObject[] cacBuocNvPrefabs;
	// Cần đổi questStepPrefabs
	

    [Header("Phần thưởng")]
    [FormerlySerializedAs("goldReward")] public int thuongVang;
	// goldReward
    [FormerlySerializedAs("experienceReward")] public int thuongKinhNghiem;
	// experienceReward
    
	// chắc chắn rằng id luôn giống tên của scriptable object
    private void OnValidate()
    {
    #if UNITY_EDITOR
        id = this.name;
        UnityEditor.EditorUtility.SetDirty(this);
    #endif
    }
}
