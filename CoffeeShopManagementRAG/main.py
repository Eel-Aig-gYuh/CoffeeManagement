from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
from sentence_transformers import SentenceTransformer
import chromadb
from chromadb.config import Settings
from typing import List, Dict
from openai import OpenAI
import re

app = FastAPI()

# Khởi tạo mô hình Sentences Transformer
model = SentenceTransformer('all-MiniLM-L6-v2')

# Khởi tạo Chroma client
chroma_client = chromadb.Client(Settings())
collection = chroma_client.create_collection(name="products")

generator = OpenAI(api_key="your_api_key")

class Product(BaseModel):
    id: int
    name: str
    description: str
    price: float


class SearchQuery(BaseModel):
    query: str
    top_k: int = 5


class ChatQuery(BaseModel):
    query: str
    top_k: int = 5


def generate_answer_llm(query: str, products: List[str], metadatas: List[Dict]) -> str:
    # Tạo context từ retrieval
    context = "\n".join([f"- {m['name']}: {m['description']} (Price: {m['price']})" for m in metadatas])

    prompt = f"""
    You are a helpful assistant.
    The user asked: "{query}"
    Here are some product details retrieved from our database:

    {context}

    Based on this information, answer the user’s question clearly and naturally.
    """

    response = generator.chat.completions.create(
        model="gpt-4o-mini",  # hoặc model khác bạn có
        messages=[
            {"role": "system", "content": "You are a product assistant."},
            {"role": "user", "content": prompt}
        ]
    )

    return response.choices[0].message.content


# Hàm tạo câu trả lời dựa trên rule-based
def generate_answer(query: str, products: List[str], product_ids: List[str], distances: List[float]) -> tuple:
    query_lower = query.lower()

    # Kiểm tra nếu không có sản phẩm relevant (distance quá cao)
    if not products or (distances and min(distances) > 1.5):
        return "I'm sorry, we don't have any products matching your request.", []

    # Xử lý câu hỏi về availability
    if any(word in query_lower for word in ['have', 'do you have', 'available', 'sell']):
        # Tìm từ khóa chính trong câu hỏi
        coffee_keywords = ['coffee', 'espresso', 'cappuccino', 'latte', 'mocha', 'americano']

        relevant_products = []
        relevant_ids = []

        # Lọc sản phẩm dựa trên distance threshold
        for i, (product, pid, distance) in enumerate(zip(products, product_ids, distances)):
            if distance < 1.2:  # Chỉ lấy sản phẩm có độ tương đồng cao
                relevant_products.append(product)
                relevant_ids.append(pid)

        if relevant_products:
            answer = f"Yes, we have several coffee options available: {', '.join(relevant_products[:3])}"
            if len(relevant_products) > 3:
                answer += f" and {len(relevant_products) - 3} more options."
            return answer, relevant_ids
        else:
            return "We don't currently have the specific product you're looking for.", []

    # Câu hỏi về giá
    elif any(word in query_lower for word in ['price', 'cost', 'how much']):
        if products:
            return f"Here are some options: {', '.join(products[:3])}. Please let me know which specific item you'd like pricing for.", product_ids[
                :3]

    # Câu hỏi chung
    else:
        if products:
            return f"Based on your question, here are some relevant products: {', '.join(products[:3])}", product_ids[
                :3]
        else:
            return "I'm not sure I understand your question. Could you please be more specific?", []

    return "How can I help you with our products?", []


# API endpoints
@app.get("/collections")
async def get_collections():
    try:
        collections = chroma_client.list_collections()
        return {"collections": [c.name for c in collections]}
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.get("/indexed-ids")
async def get_indexed_ids():
    try:
        results = collection.get(include=[])
        return {"ids": results["ids"]}
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/index")
async def index_products(products: List[Product]):
    try:
        documents = [f"{p.name} {p.description}" for p in products]
        embeddings = model.encode(documents).tolist()
        ids = [str(p.id) for p in products]

        # Lưu metadata bao gồm cả price
        metadatas = [{"name": p.name, "description": p.description, "price": p.price} for p in products]

        collection.upsert(
            documents=documents,
            embeddings=embeddings,
            ids=ids,
            metadatas=metadatas
        )
        return {"status": "Indexed successfully", "count": len(products)}
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/search")
async def search_products(query: SearchQuery):
    try:
        query_embedding = model.encode(query.query).tolist()
        results = collection.query(
            query_embeddings=[query_embedding],
            n_results=query.top_k,
            include=["documents", "distances", "metadatas"]
        )

        return {
            "ids": results["ids"][0],
            "distances": results["distances"][0],
            "documents": results["documents"][0],
            "metadatas": results["metadatas"][0]
        }
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/chat")
async def chat(query: ChatQuery):
    try:
        # Retrieval: Tìm sản phẩm liên quan
        query_embedding = model.encode(query.query).tolist()
        results = collection.query(
            query_embeddings=[query_embedding],
            n_results=query.top_k,
            include=["documents", "distances", "metadatas"]
        )

        if not results["documents"] or not results["documents"][0]:
            return {
                "answer": "I don't have any product information available at the moment.",
                "productIds": []
            }

        products = results["documents"][0]
        product_ids = results["ids"][0]
        distances = results["distances"][0]

        # Generation: Tạo câu trả lời bằng rule-based approach
        # answer, relevant_ids = generate_answer(query.query, products, product_ids, distances)

        # Tạo câu hỏi bằng llm
        answer = generate_answer_llm(query.query, products, results["metadatas"][0])

        # return {
        #     "answer": answer,
        #     "productIds": relevant_ids,
        #     "debug": {
        #         "found_products": len(products),
        #         "distances": distances[:3],
        #         "top_products": products[:3]
        #     }
        # }

        return {
            "answer": answer,
            "productIds":  results["ids"][0],
            "debug": {
                "found_products": len(products),
                "distances": distances[:3],
                "top_products": products[:3]
            }
        }
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


if __name__ == "__main__":
    import uvicorn

    uvicorn.run(app, host="0.0.0.0", port=8001)