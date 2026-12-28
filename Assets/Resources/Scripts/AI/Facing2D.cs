using UnityEngine;

// Hướng mặt của nhân vật 2D, cùng quy ước với Player: quay mặt trái = rotation Y 180.
// Cũng tính cả trường hợp lật bằng scale.x âm.
public static class Facing2D
{
    public static float Get(Transform t)
    {
        return Mathf.Sign(t.right.x) * Mathf.Sign(t.lossyScale.x);
    }

    public static void Set(Transform t, float dir)
    {
        if (dir != 0f && Mathf.Sign(dir) != Get(t))
            t.rotation = dir < 0f ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
    }

    // Còn đất phía trước (theo dir) không: bắn tia xuống ngay trước mép collider, tìm layer Ground hoặc GroundBelow
    // trong khoảng maxDrop dưới chân. Không có collider thì coi như còn đất.
    // Đang đi xuống dốc thì cộng thêm độ hạ của dốc dọc bề ngang collider, để dốc không bị coi là mép vực.
    public static bool GroundAhead(Transform t, float dir, float lookAhead = 0.2f, float maxDrop = 0.6f)
    {
        var col = t.GetComponent<Collider2D>();
        if (col == null || dir == 0f)
            return true;
        Bounds b = col.bounds;
        Vector2 normal = GroundNormal(b, b.center.x);
        if (normal.y >= 0.99f) // tới chân dốc: thân đã qua chỗ phẳng nhưng mép sau còn kê trên dốc
            normal = GroundNormal(b, b.center.x - Mathf.Sign(dir) * b.extents.x);
        if (normal.x * dir > 0f && normal.y > 0.3f)
            maxDrop += (b.size.x + lookAhead) * Mathf.Abs(normal.x) / normal.y;
        var origin = new Vector2(b.center.x + Mathf.Sign(dir) * (b.extents.x + lookAhead), b.min.y + 0.1f);
        return Physics2D.Raycast(origin, Vector2.down, 0.1f + maxDrop, LayerMask.GetMask("Ground", "GroundBelow")).collider != null;
    }

    // Pháp tuyến mặt đất dưới chân tại x; không có đất thì trả về hướng lên (coi như phẳng).
    // Collider hình hộp đứng trên dốc chỉ chạm bằng góc, nên giữa đáy cách mặt dốc một đoạn: dò sâu thêm nửa bề rộng.
    private static Vector2 GroundNormal(Bounds b, float x)
    {
        var hit = Physics2D.Raycast(new Vector2(x, b.center.y), Vector2.down, b.extents.y + b.extents.x, LayerMask.GetMask("Ground", "GroundBelow"));
        return hit.collider != null ? hit.normal : Vector2.up;
    }

    // Dò cả hai mép: ở chân dốc chỉ một góc collider chạm dốc cũng đủ bị đẩy trượt ra.
    private static bool OnSlope(Transform t)
    {
        var col = t.GetComponent<Collider2D>();
        if (col == null)
            return false;
        Bounds b = col.bounds;
        return GroundNormal(b, b.center.x).y < 0.99f || GroundNormal(b, b.min.x).y < 0.99f || GroundNormal(b, b.max.x).y < 0.99f;
    }

    // Đi ngang theo dir (-1/0/1). Có Rigidbody2D thì đặt vận tốc ngang, không thì dời transform.
    // Collider enemy không có ma sát: đứng yên trên dốc thì khóa trục X để không bị trọng lực kéo trượt xuống.
    public static void MoveX(Transform t, Rigidbody2D rb, float dir, float speed)
    {
        if (rb != null)
        {
            rb.linearVelocityX = dir * speed;
            if (dir * speed == 0f && OnSlope(t))
                rb.constraints |= RigidbodyConstraints2D.FreezePositionX;
            else
                rb.constraints &= ~RigidbodyConstraints2D.FreezePositionX;
        }
        else
            t.position += Vector3.right * (dir * speed * Time.deltaTime);
    }
}
