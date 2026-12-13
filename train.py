"""Train the framing-correction model and export it to ONNX for Sentis.

Run from the Unity project root (the folder that contains Assets/):
    python train.py
"""
import glob
import json
import os

import numpy as np
import torch
import torch.nn as nn
from torch.utils.data import DataLoader, TensorDataset, random_split

DATA_DIR = "CinematicTrainingData"     # written by the tool, next to Assets/
INPUT_SIZE = 25                        # CinematicFeatures.InputSize
OUTPUT_SIZE = 8                        # CinematicFeatures.OutputSize
SCHEMA_VERSION = 1                     # CinematicFeatures.SchemaVersion


def load_dataset(folder):
    xs, ys = [], []
    pattern = os.path.join(folder, "**", "*.json")
    for path in glob.glob(pattern, recursive=True):
        with open(path, encoding="utf-8") as f:
            ex = json.load(f)
        if ex.get("schemaVersion") != SCHEMA_VERSION:
            continue                   # skip files from an older encoding
        xs.append(ex["input"])
        ys.append(ex["target"])
    if len(xs) < 50:
        raise SystemExit(f"Only {len(xs)} examples in {folder}. Log more first.")
    x = torch.tensor(np.array(xs, dtype=np.float32))
    y = torch.tensor(np.array(ys, dtype=np.float32))
    assert x.shape[1] == INPUT_SIZE and y.shape[1] == OUTPUT_SIZE, (x.shape, y.shape)
    return TensorDataset(x, y)


class FramingNet(nn.Module):
    def __init__(self, in_dim, out_dim):
        super().__init__()
        self.net = nn.Sequential(
            nn.Linear(in_dim, 128), nn.ReLU(),
            nn.Linear(128, 128), nn.ReLU(),
            nn.Linear(128, 64), nn.ReLU(),
            nn.Linear(64, out_dim),
        )
        # Start by predicting "no correction", the safest output.
        nn.init.zeros_(self.net[-1].weight)
        nn.init.zeros_(self.net[-1].bias)

    def forward(self, x):
        return self.net(x)


def main():
    torch.manual_seed(0)
    dataset = load_dataset(DATA_DIR)

    n_val = max(1, int(0.15 * len(dataset)))
    train_ds, val_ds = random_split(dataset, [len(dataset) - n_val, n_val])
    train_dl = DataLoader(train_ds, batch_size=32, shuffle=True)
    val_dl = DataLoader(val_ds, batch_size=256)

    model = FramingNet(INPUT_SIZE, OUTPUT_SIZE)
    opt = torch.optim.Adam(model.parameters(), lr=1e-3, weight_decay=1e-4)
    loss_fn = nn.MSELoss()

    best_val, best_state, patience = float("inf"), None, 0
    for epoch in range(500):
        model.train()
        for xb, yb in train_dl:
            loss = loss_fn(model(xb), yb)
            opt.zero_grad()
            loss.backward()
            opt.step()

        model.eval()
        with torch.no_grad():
            val = sum(loss_fn(model(xb), yb).item() * len(xb) for xb, yb in val_dl) / n_val

        if val < best_val - 1e-7:
            best_val, patience = val, 0
            best_state = {k: v.clone() for k, v in model.state_dict().items()}
        else:
            patience += 1

        if epoch % 20 == 0:
            print(f"epoch {epoch:3d}  validation loss {val:.6f}")
        if patience >= 40:                 # stop when validation stops improving
            print(f"early stop at epoch {epoch}")
            break

    model.load_state_dict(best_state)
    model.eval()
    dummy = torch.zeros(1, INPUT_SIZE)
    torch.onnx.export(
        model, (dummy,), "cinematic_framing.onnx",
        input_names=["scene_input"],
        output_names=["camera_delta"],
        opset_version=18,
    )
    print(f"saved cinematic_framing.onnx (best validation loss {best_val:.6f})")


if __name__ == "__main__":
    main()
