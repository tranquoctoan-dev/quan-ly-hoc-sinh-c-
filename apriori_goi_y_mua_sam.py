# -*- coding: utf-8 -*-
"""
ĐỀ TÀI: ỨNG DỤNG THUẬT TOÁN APRIORI GỢI Ý MUA SẮM
Chương trình phân tích dữ liệu giỏ hàng, sinh luật kết hợp và gợi ý sản phẩm.
Kết quả được in ra console và vẽ Figure để chụp đưa vào báo cáo.
"""
import csv
from collections import Counter

import pandas as pd
import matplotlib.pyplot as plt
from mlxtend.preprocessing import TransactionEncoder
from mlxtend.frequent_patterns import apriori, association_rules


# 0. HÀM TIỆN ÍCH VẼ BẢNG BẰNG MATPLOTLIB (HÌNH / BẢNG)
def show_table_figure(df: pd.DataFrame,
                      title: str = "",
                      filename: str | None = None,
                      max_rows: int = 12):
    """
    Vẽ một bảng (table) bằng matplotlib từ DataFrame.
    - df      : DataFrame muốn hiển thị
    - title   : tiêu đề hình / bảng (ghi đúng tên Hình 3.x / Bảng 3.x)
    - filename: nếu != None thì lưu ảnh ra file PNG với tên này
    - max_rows: số dòng tối đa hiển thị (để bảng không quá dài)
    """
    df = df.head(max_rows).copy()

    # Kích thước figure phụ thuộc số cột / số dòng để nhìn cho rõ
    n_rows, n_cols = df.shape
    fig_width = min(18, 2 + 1.5 * n_cols)
    fig_height = 1.2 + 0.5 * (n_rows + 1)

    fig, ax = plt.subplots(figsize=(fig_width, fig_height))
    ax.set_axis_off()

    table = ax.table(
        cellText=df.values,
        colLabels=df.columns,
        loc='center',
        cellLoc='center'
    )

    table.auto_set_font_size(False)
    table.set_fontsize(9)
    table.scale(1.0, 1.3)

    ax.set_title(title, pad=10, fontsize=12, fontweight='bold')

    plt.tight_layout()
    if filename:
        plt.savefig(filename, dpi=200, bbox_inches='tight')
    plt.show()


# 1. ĐỌC VÀ CHUẨN HÓA DỮ LIỆU

def load_transactions(csv_path: str):
    """
    Đọc file CSV, mỗi dòng là một giao dịch.
    Mỗi ô (cell) là tên 1 sản phẩm (như trong file Excel bạn đã tạo).
    Kết quả trả về: danh sách các giao dịch, mỗi giao dịch là list tên sản phẩm.
    """
    transactions: list[list[str]] = []

    with open(csv_path, "r", encoding="utf-8") as f:
        reader = csv.reader(f)
        for row in reader:
            items: list[str] = []

            for cell in row:
                # Trong trường hợp 1 ô có chứa nhiều tên sản phẩm phân cách bằng dấu phẩy
                # thì tách nhỏ ra. Nếu chỉ 1 tên thì cũng không sao.
                parts = [p.strip() for p in cell.split(",") if p.strip() != ""]
                items.extend(parts)

            if items:
                transactions.append(items)

    return transactions


def basic_statistics(transactions):
    """
    Thống kê tổng quan để đưa vào phần Kết luận.
    In ra console theo dạng bảng đẹp để chụp màn hình nếu cần.
    """
    num_transactions = len(transactions)

    # Đếm số sản phẩm khác nhau
    all_items = set()
    for t in transactions:
        all_items.update(t)
    num_products = len(all_items)

    # Đếm số giao dịch trùng lặp (cùng tổ hợp mặt hàng)
    as_tuples = pd.Series([tuple(sorted(t)) for t in transactions])
    num_dup = as_tuples.duplicated().sum()
    dup_percent = num_dup / num_transactions * 100 if num_transactions > 0 else 0.0

    print("\n== BẮT ĐẦU PHÂN TÍCH DỮ LIỆU GIỎ HÀNG BẰNG APRIORI ==")
    print("========================================================\n")

    print("BẢNG 3.1*. THỐNG KÊ TỔNG QUAN DỮ LIỆU (DÙNG CHO KẾT LUẬN)")
    print("==========================================================")
    print(f"{'Chỉ tiêu':40} | {'Giá trị':>15}")
    print("-" * 60)
    print(f"{'Số lượng giao dịch':40} | {num_transactions:15d}")
    print(f"{'Số lượng sản phẩm khác nhau':40} | {num_products:15d}")
    print(f"{'Số giao dịch trùng lặp':40} | {num_dup:15d}")
    print(f"{'Tỷ lệ giao dịch trùng lặp (%)':40} | {dup_percent:15.2f}")
    print()

    return num_transactions, num_products, num_dup, dup_percent


# 2. MÃ HÓA GIAO DỊCH → MA TRẬN NHỊ PHÂN (HÌNH 3.1)

def encode_transactions(transactions):
    """
    Dùng TransactionEncoder để chuyển danh sách giao dịch sang DataFrame nhị phân.
    Đồng thời vẽ Hình 3.1 (khung dữ liệu dạng nhị phân).
    """
    te = TransactionEncoder()
    te_array = te.fit(transactions).transform(transactions)
    df_binary = pd.DataFrame(te_array, columns=te.columns_)

    print("HÌNH 3.1. VÍ DỤ 5 DÒNG ĐẦU CỦA MA TRẬN NHỊ PHÂN")
    print("=================================================")
    print(df_binary.head())
    print()

    # Chuẩn bị DataFrame đẹp để vẽ
    df_head = df_binary.head().reset_index()
    df_head = df_head.rename(columns={"index": "STT"})

    show_table_figure(
        df_head,
        title="HÌNH 3.1. KHUNG DỮ LIỆU DẠNG NHỊ PHÂN",
        filename="hinh_3_1_khung_du_lieu_nhi_phan.png"
    )

    return df_binary


# 3. PHÂN TÍCH TẦN SUẤT SẢN PHẨM – HÌNH 3.5 (BIỂU ĐỒ)

def analyze_item_frequency(df_binary, top_n=30):
    """
    Đếm số lần xuất hiện của từng sản phẩm và vẽ biểu đồ cột.
    Đây sẽ là Hình 3.5 trong báo cáo.
    """
    counts = df_binary.sum(axis=0).sort_values(ascending=False)

    print("BẢNG *. TOP SẢN PHẨM XUẤT HIỆN NHIỀU NHẤT")
    print("==========================================")
    print(counts.head(20))
    print()

    top_counts = counts.head(top_n)

    plt.figure(figsize=(14, 6))
    plt.bar(range(len(top_counts)), top_counts.values)
    plt.xticks(range(len(top_counts)), top_counts.index,
               rotation=45, ha='right')
    plt.xlabel("Sản phẩm")
    plt.ylabel("Số lần xuất hiện trong các giao dịch")
    plt.title(f"HÌNH 3.5. TOP {top_n} SẢN PHẨM XUẤT HIỆN NHIỀU NHẤT")
    plt.tight_layout()
    plt.savefig("hinh_3_5_top_san_pham.png", dpi=200, bbox_inches='tight')
    plt.show()

    return counts

# 4. ÁP DỤNG APRIORI – TẬP MỤC THƯỜNG XUYÊN (HÌNH/BẢNG)

def mine_frequent_itemsets(df_binary, min_support=0.015):
    """
    Chạy Apriori để tìm các tập mục thường xuyên.
    Sinh ra:
    - Hình 3.2: Một phần kết quả các tập mục thường xuyên tìm được
    - Bảng 3.1: Ví dụ một số tập mục thường xuyên và độ hỗ trợ
    Đồng thời lưu full kết quả ra frequent_itemsets.csv (tên cột tiếng Việt).
    """
    frequent = apriori(df_binary, min_support=min_support, use_colnames=True)
    frequent["length"] = frequent["itemsets"].apply(len)

    # Lấy một phần kết quả để trình bày
    top_itemsets = frequent.sort_values("support", ascending=False).head(15)

    print("HÌNH 3.2. MỘT PHẦN KẾT QUẢ CÁC TẬP MỤC THƯỜNG XUYÊN TÌM ĐƯỢC")
    print("================================================================")
    print(top_itemsets)
    print()

    # Chuyển frozenset -> chuỗi để đọc cho dễ
    top_itemsets_display = top_itemsets.copy()
    top_itemsets_display["itemsets"] = top_itemsets_display["itemsets"].apply(
        lambda s: ", ".join(sorted(list(s)))
    )

    # Hình 3.2
    show_table_figure(
        top_itemsets_display[["itemsets", "support"]],
        title="HÌNH 3.2. MỘT PHẦN KẾT QUẢ CÁC TẬP MỤC THƯỜNG XUYÊN",
        filename="hinh_3_2_tap_muc_thuong_xuyen.png"
    )

    # Bảng 3.1 – ví dụ một số tập mục thường xuyên và độ hỗ trợ (10 dòng đầu)
    bang_3_1 = top_itemsets_display[["itemsets", "support"]].head(10)
    bang_3_1 = bang_3_1.rename(columns={
        "itemsets": "Tập mục",
        "support": "Độ hỗ trợ"
    })

    print("BẢNG 3.1. VÍ DỤ MỘT SỐ TẬP MỤC THƯỜNG XUYÊN VÀ ĐỘ HỖ TRỢ")
    print("========================================================")
    print(bang_3_1)
    print()

    show_table_figure(
        bang_3_1,
        title="BẢNG 3.1. VÍ DỤ MỘT SỐ TẬP MỤC THƯỜNG XUYÊN VÀ ĐỘ HỖ TRỢ",
        filename="bang_3_1_vi_du_tap_muc_va_do_ho_tro.png"
    )

    # Thống kê theo độ dài (nếu muốn dùng cho kết luận)
    stats = (
        frequent.groupby("length")["support"]
        .agg(["count", "mean", "max"])
        .reset_index()
        .rename(columns={
            "length": "Độ dài tập mục",
            "count": "Số lượng tập mục",
            "mean": "Hỗ trợ trung bình",
            "max": "Hỗ trợ lớn nhất"
        })
    )

    # Lưu file CSV tên cột tiếng Việt cho tiện copy sang Excel
    frequent_vn = frequent.rename(columns={
        "itemsets": "tap_muc",
        "support": "do_ho_tro",
        "length": "do_dai"
    })
    frequent_vn.to_csv("frequent_itemsets.csv",
                       index=False, encoding="utf-8-sig")
    print("Đã lưu frequent_itemsets.csv (tên cột tiếng Việt).")

    return frequent, stats


# 5. SINH LUẬT KẾT HỢP – HÌNH 3.3, 3.4 & BẢNG 3.2

def mine_association_rules(frequent, min_confidence=0.3):
    """
    Sinh các luật kết hợp từ tập mục thường xuyên.
    Sinh:
    - Hình 3.3: Bảng các luật kết hợp sau khi sinh
    - Hình 3.4: Một số luật kết hợp có giá trị đánh giá cao
    - Bảng 3.2: Một số luật kết hợp tiêu biểu rút trích từ dữ liệu
    Đồng thời lưu association_rules.csv (tên cột tiếng Việt).
    """
    rules = association_rules(
        frequent,
        metric="confidence",
        min_threshold=min_confidence
    )

    rules_sorted_lift = rules.sort_values("lift", ascending=False)

    print("HÌNH 3.3. BẢNG CÁC LUẬT KẾT HỢP SAU KHI SINH (MỘT PHẦN)")
    print("=======================================================")
    print(rules_sorted_lift.head(10))
    print()

    # Chuẩn hóa hiển thị: chuyển frozenset thành chuỗi
    def frozenset_to_str(fs):
        return ", ".join(sorted(list(fs)))

    rules_display = rules_sorted_lift.copy()
    rules_display["antecedents"] = rules_display["antecedents"].apply(frozenset_to_str)
    rules_display["consequents"] = rules_display["consequents"].apply(frozenset_to_str)

    cols_basic = ["antecedents", "consequents",
                  "support", "confidence", "lift"]

    # Hình 3.3 – bảng tất cả luật (10 dòng đầu)
    show_table_figure(
        rules_display[cols_basic].head(10),
        title="HÌNH 3.3. MỘT PHẦN CÁC LUẬT KẾT HỢP SAU KHI SINH",
        filename="hinh_3_3_luat_ket_hop.png"
    )

    # Hình 3.4 – một số luật có giá trị đánh giá cao (theo lift)
    show_table_figure(
        rules_display[cols_basic].head(10),
        title="HÌNH 3.4. MỘT SỐ LUẬT KẾT HỢP CÓ GIÁ TRỊ LIFT CAO NHẤT",
        filename="hinh_3_4_luat_lift_cao.png"
    )

    # Bảng 3.2 – một số luật kết hợp tiêu biểu
    bang_3_2 = rules_display[cols_basic].head(10).rename(columns={
        "antecedents": "Vế trái (Tiền đề)",
        "consequents": "Vế phải (Hậu quả)",
        "support": "Độ hỗ trợ",
        "confidence": "Độ tin cậy",
        "lift": "Độ nâng"
    })

    print("BẢNG 3.2. MỘT SỐ LUẬT KẾT HỢP TIÊU BIỂU RÚT TRÍCH TỪ DỮ LIỆU")
    print("============================================================")
    print(bang_3_2)
    print()

    show_table_figure(
        bang_3_2,
        title="BẢNG 3.2. MỘT SỐ LUẬT KẾT HỢP TIÊU BIỂU",
        filename="bang_3_2_luat_tieu_bieu.png"
    )

    # Lưu file CSV đầy đủ (tên cột tiếng Việt)
    rules_vn = rules_sorted_lift.rename(columns={
        "antecedents": "ve_trai",
        "consequents": "ve_phai",
        "support": "do_ho_tro",
        "confidence": "do_tin_cay",
        "lift": "do_nang",
        "leverage": "don_bay",
        "conviction": "do_tin_nhiem"
    })
    rules_vn.to_csv("association_rules.csv",
                    index=False, encoding="utf-8-sig")
    print("Đã lưu association_rules.csv (tên cột tiếng Việt).")

    return rules_sorted_lift


# 6. HÀM GỢI Ý SẢN PHẨM (DEMO)

def recommend_products(user_items, rules, top_n=5):
    """
    Gợi ý sản phẩm dựa trên giỏ hàng hiện tại của người dùng.
    user_items: list[str]
    rules     : DataFrame luật kết hợp (dạng gốc, chưa đổi tên cột).
    """
    user_set = set(item.strip().lower() for item in user_items if item.strip())
    if not user_set:
        return []

    def antecedent_matches(ante):
        ante_set = set(a.lower() for a in ante)
        return user_set.issubset(ante_set)

    candidate = rules[rules["antecedents"].apply(antecedent_matches)]

    score_counter = Counter()
    for _, row in candidate.iterrows():
        for prod in row["consequents"]:
            prod_l = prod.lower()
            if prod_l in user_set:
                continue
            score = row["confidence"] * row["lift"]
            score_counter[prod] += score

    recommended = score_counter.most_common(top_n)
    return recommended


# 7. HÀM MAIN – CHẠY TOÀN BỘ QUY TRÌNH

def main():
    csv_path = "cuahangtaphoa.csv"  # Đặt file CSV cạnh file .py

    # 1. Đọc dữ liệu
    transactions = load_transactions(csv_path)

    # 2. Thống kê tổng quan
    basic_statistics(transactions)

    # 3. Mã hóa sang dạng nhị phân + Hình 3.1
    df_binary = encode_transactions(transactions)

    # 4. Phân tích tần suất sản phẩm + Hình 3.5
    analyze_item_frequency(df_binary, top_n=30)

    # 5. Tìm tập mục thường xuyên + Hình 3.2 + Bảng 3.1
    frequent, stats = mine_frequent_itemsets(df_binary, min_support=0.015)

    # 6. Sinh luật kết hợp + Hình 3.3, 3.4 + Bảng 3.2
    rules = mine_association_rules(frequent, min_confidence=0.3)

    # 7. Demo gợi ý sản phẩm (dùng ở cuối chương 3 nếu muốn)
    print("===== THỬ GỢI Ý SẢN PHẨM (PHẦN DEMO) =====")
    raw_input_items = input(
        "Nhập các sản phẩm đã chọn (cách nhau bằng dấu phẩy, ví dụ: sua tuoi,banh mi): "
    )
    user_items = [s.strip() for s in raw_input_items.split(",")]
    suggestions = recommend_products(user_items, rules, top_n=5)

    if not suggestions:
        print("Chưa tìm được gợi ý phù hợp cho giỏ hàng này.")
    else:
        print("Các sản phẩm nên gợi ý thêm:")
        for prod, score in suggestions:
            print(f"  - {prod} (điểm gợi ý xấp xỉ {score:.3f})")


if __name__ == "__main__":
    main()
